using System.Diagnostics;
using CisSimulator.Models;

namespace CisSimulator.Services
{
    public class SimulatorEngine
    {
        private readonly SimulatorOptions _options;
        private static readonly object _consoleLock = new();
        private int _totalRequests;
        private int _successCount;
        private int _failureCount;

        public SimulatorEngine(SimulatorOptions options)
        {
            _options = options;
        }

        public async Task RunAsync()
        {
            PrintBanner();

            var globalStopwatch = Stopwatch.StartNew();
            var tasks = new List<Task>();

            for (int i = 1; i <= _options.UserCount; i++)
            {
                int userId = i;
                tasks.Add(Task.Run(() => SimulateUserAsync(userId)));
            }

            await Task.WhenAll(tasks);
            globalStopwatch.Stop();

            PrintSummary(globalStopwatch.Elapsed);
        }

        private async Task SimulateUserAsync(int userId)
        {
            var username = DataGenerator.GenerateUsername(userId);
            var authClient = CreateClient(_options.AuthUrl);
            var cisClient = CreateClient(_options.ApiUrl);

            LogInfo(userId, $"Iniciando simulação para [{username}]...");

            // ── 1. Login (via Users API - Java) ─────────────
            var loginResult = await ExecuteWithMetrics(userId, "LOGIN", async () =>
            {
                var response = await authClient.LoginAsync(username, DataGenerator.GeneratePassword());
                if (response != null)
                {
                    cisClient.SetAuthToken(response.Token);
                    return true;
                }
                return false;
            });

            if (!loginResult)
            {
                LogWarning(userId, "Login falhou — continuando sem autenticação (operações protegidas podem falhar).");
            }

            // ── 2. Criar Tópico (via CIS API - C#) ──────────
            TopicResponse? createdTopic = null;
            await ExecuteWithMetrics(userId, "CRIAR TÓPICO", async () =>
            {
                createdTopic = await cisClient.CreateTopicAsync(
                    DataGenerator.GenerateTopicTitle(),
                    DataGenerator.GenerateTopicDescription()
                );
                return createdTopic != null;
            });

            // ── 3. Listar Tópicos ───────────────────────────
            List<TopicResponse> topics = new();
            await ExecuteWithMetrics(userId, "LISTAR TÓPICOS", async () =>
            {
                topics = await cisClient.GetTopicsAsync();
                return topics.Count > 0;
            });

            if (topics.Count == 0)
            {
                LogWarning(userId, "Nenhum tópico encontrado. Encerrando ciclo.");
                return;
            }

            // ── 4. Enviar Ideias em Tópicos Aleatórios ──────
            var random = new Random();
            int ideaCount = random.Next(1, 4); // 1 a 3 ideias

            for (int i = 0; i < ideaCount; i++)
            {
                var targetTopic = topics[random.Next(topics.Count)];
                await ExecuteWithMetrics(userId, $"CRIAR IDEIA (Tópico #{targetTopic.Id})", async () =>
                {
                    var idea = await cisClient.CreateIdeaAsync(
                        targetTopic.Id,
                        DataGenerator.GenerateIdeaDescription()
                    );
                    return idea != null;
                });
            }

            // ── 5. Listar Ideias e Votar ────────────────────
            // Para cumprir o requisito de "distribuição aleatória", vamos escolher
            // até 2 tópicos aleatórios para votar em suas ideias.
            int topicsToVoteCount = Math.Min(random.Next(1, 3), topics.Count);
            var selectedTopicsForVoting = topics.OrderBy(_ => random.Next()).Take(topicsToVoteCount);

            foreach (var topic in selectedTopicsForVoting)
            {
                List<IdeaResponse> ideas = new();
                await ExecuteWithMetrics(userId, $"LISTAR IDEIAS (Tópico #{topic.Id})", async () =>
                {
                    ideas = await cisClient.GetIdeasAsync(topic.Id);
                    return ideas.Count > 0;
                });

                if (ideas.Count > 0)
                {
                    int voteCount = Math.Min(random.Next(1, 3), ideas.Count); // 1 a 2 votos por tópico
                    var ideasToVote = ideas.OrderBy(_ => random.Next()).Take(voteCount).ToList();

                    foreach (var idea in ideasToVote)
                    {
                        await ExecuteWithMetrics(userId, $"VOTAR (Ideia #{idea.Id})", async () =>
                        {
                            return await cisClient.VoteAsync(idea.Id);
                        });
                    }
                }
                else
                {
                    LogWarning(userId, $"Nenhuma ideia encontrada para votar no Tópico #{topic.Id}.");
                }
            }

            LogSuccess(userId, "Ciclo completo ✓");
        }

        private async Task<bool> ExecuteWithMetrics(int userId, string operation, Func<Task<bool>> action)
        {
            var sw = Stopwatch.StartNew();
            Interlocked.Increment(ref _totalRequests);

            try
            {
                var result = await action();
                sw.Stop();

                if (result)
                {
                    Interlocked.Increment(ref _successCount);
                    LogSuccess(userId, $"{operation} — {sw.ElapsedMilliseconds}ms");
                }
                else
                {
                    Interlocked.Increment(ref _failureCount);
                    LogError(userId, $"{operation} — FALHOU — {sw.ElapsedMilliseconds}ms");
                }

                return result;
            }
            catch (Exception ex)
            {
                sw.Stop();
                Interlocked.Increment(ref _failureCount);
                LogError(userId, $"{operation} — ERRO: {ex.Message} — {sw.ElapsedMilliseconds}ms");
                return false;
            }
        }

        private CisApiClient CreateClient(string baseUrl)
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            return new CisApiClient(httpClient);
        }

        // ── Console Logging (thread-safe, colorido) ─────────

        private void LogInfo(int userId, string message)
        {
            lock (_consoleLock)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"  [User {userId:D3}] ");
                Console.ResetColor();
                Console.WriteLine(message);
            }
        }

        private void LogSuccess(int userId, string message)
        {
            lock (_consoleLock)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"  ✅ [User {userId:D3}] ");
                Console.ResetColor();
                Console.WriteLine(message);
            }
        }

        private void LogWarning(int userId, string message)
        {
            lock (_consoleLock)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"  ⚠️  [User {userId:D3}] ");
                Console.ResetColor();
                Console.WriteLine(message);
            }
        }

        private void LogError(int userId, string message)
        {
            lock (_consoleLock)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"  ❌ [User {userId:D3}] ");
                Console.ResetColor();
                Console.WriteLine(message);
            }
        }

        private void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine();
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("║         CIS SIMULATOR — Teste de Carga               ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣");
            Console.ResetColor();
            Console.Write("║  Usuários: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{_options.UserCount,-5}");
            Console.ResetColor();
            Console.WriteLine("                                    ║");
            Console.Write("║  Auth URL: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"{_options.AuthUrl,-43}");
            Console.ResetColor();
            Console.WriteLine("║");
            Console.Write("║  CIS URL:  ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{_options.ApiUrl,-43}");
            Console.ResetColor();
            Console.WriteLine("║");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        private void PrintSummary(TimeSpan elapsed)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("║               RELATÓRIO DE SIMULAÇÃO                 ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣");
            Console.ResetColor();

            Console.Write("║  Total de requisições:  ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{_totalRequests,-31}");
            Console.ResetColor();
            Console.WriteLine("║");

            Console.Write("║  Sucesso:               ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"{_successCount,-30}");
            Console.ResetColor();
            Console.WriteLine("║");

            Console.Write("║  Falhas:                ");
            Console.ForegroundColor = _failureCount > 0 ? ConsoleColor.Red : ConsoleColor.Green;
            Console.Write($"{_failureCount,-30}");
            Console.ResetColor();
            Console.WriteLine("║");

            Console.Write("║  Tempo total:           ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{elapsed.TotalSeconds:F2}s{"",-27}");
            Console.ResetColor();
            Console.WriteLine("║");

            var successRate = _totalRequests > 0
                ? (double)_successCount / _totalRequests * 100
                : 0;
            Console.Write("║  Taxa de sucesso:       ");
            Console.ForegroundColor = successRate >= 80 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write($"{successRate:F1}%{"",-28}");
            Console.ResetColor();
            Console.WriteLine("║");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}

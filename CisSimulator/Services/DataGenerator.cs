namespace CisSimulator.Services
{
    public static class DataGenerator
    {
        private static readonly Random _random = new();

        private static readonly string[] TopicTitles =
        {
            "Melhoria no fluxo de onboarding",
            "Automatização de relatórios mensais",
            "Novo painel de métricas em tempo real",
            "Redução de tempo de resposta da API",
            "Integração com serviços de notificação",
            "Refatoração do módulo de autenticação",
            "Implementação de cache distribuído",
            "Migração para arquitetura de microsserviços",
            "Sistema de feedback do usuário",
            "Otimização de queries no banco de dados",
            "Pipeline de CI/CD aprimorado",
            "Novo sistema de permissões granulares",
            "Módulo de exportação de dados",
            "Dashboard de monitoramento de saúde",
            "Estratégia de testes automatizados"
        };

        private static readonly string[] TopicDescriptions =
        {
            "Proposta para aprimorar a experiência do usuário e aumentar a retenção na plataforma.",
            "Estratégia técnica para escalar a infraestrutura com menor custo operacional.",
            "Iniciativa para melhorar a observabilidade e tempo de resposta a incidentes.",
            "Projeto de refatoração visando maior manutenibilidade e testabilidade do código.",
            "Análise de viabilidade para adoção de novas tecnologias no ecossistema atual.",
            "Plano de ação para reduzir a dívida técnica acumulada nos últimos sprints.",
            "Proposta de novo módulo para atender requisitos regulatórios emergentes.",
            "Estudo de caso sobre implementação de padrões de design para resiliência."
        };

        private static readonly string[] IdeaDescriptions =
        {
            "Podemos utilizar WebSockets para atualizações em tempo real, eliminando polling.",
            "Sugiro implementar um sistema de filas com RabbitMQ para processar tarefas assíncronas.",
            "Uma abordagem seria criar um middleware de cache com Redis para reduzir latência.",
            "Devemos considerar GraphQL para endpoints com múltiplas consultas relacionadas.",
            "Proposta de usar feature flags para deploy gradual e redução de riscos em produção.",
            "Implementar health checks automatizados com alertas via Slack e email integrados.",
            "Criar uma camada de abstração para facilitar a troca de providers de cloud.",
            "Adotar o padrão CQRS para separar operações de leitura e escrita na aplicação.",
            "Utilizar Docker Compose para padronizar o ambiente de desenvolvimento local.",
            "Implementar rate limiting por usuário para proteger a API contra abuso.",
            "Migrar os logs para formato estruturado usando Serilog com sink no Elasticsearch.",
            "Criar um SDK interno para padronizar a comunicação entre microsserviços."
        };

        public static string GenerateTopicTitle()
        {
            return TopicTitles[_random.Next(TopicTitles.Length)];
        }

        public static string GenerateTopicDescription()
        {
            return TopicDescriptions[_random.Next(TopicDescriptions.Length)];
        }

        public static string GenerateIdeaDescription()
        {
            return IdeaDescriptions[_random.Next(IdeaDescriptions.Length)];
        }

        public static string GenerateUsername(int userId)
        {
            return $"simulator_user_{userId}";
        }

        public static string GeneratePassword()
        {
            return "Sim@2026!Pass";
        }
    }
}

using petshop.Models;

namespace petshop.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(PetshopContext context)
        {
            if (context.Tutores.Any())
                return;
            var tutor1 = new Tutor { Nome = "Camila Ribeiro", Telefone = "(11) 98765-4321", Email = "camila.ribeiro@email.com", CPF = "123.456.789-01" };
            var tutor2 = new Tutor { Nome = "Lucas Fernandes", Telefone = "(11) 97654-3210", Email = "lucas.fernandes@email.com", CPF = "234.567.890-12" };
            var tutor3 = new Tutor { Nome = "Juliana Martins", Telefone = "(11) 96543-2109", Email = "juliana.martins@email.com", CPF = "345.678.901-23" };

            context.Tutores.AddRange(tutor1, tutor2, tutor3);
            await context.SaveChangesAsync();
            var animal1 = new Animal { Nome = "Thor", Especie = "Cachorro", Raca = "Golden Retriever", Porte = "Grande", DataNascimento = DateTime.Now.AddYears(-3), TutorId = tutor1.Id };
            var animal2 = new Animal { Nome = "Mia", Especie = "Gato", Raca = "Siamês", Porte = "Pequeno", DataNascimento = DateTime.Now.AddYears(-2), TutorId = tutor2.Id };
            var animal3 = new Animal { Nome = "Bob", Especie = "Cachorro", Raca = "Shih-tzu", Porte = "Pequeno", DataNascimento = DateTime.Now.AddYears(-4), TutorId = tutor3.Id };
            var animal4 = new Animal { Nome = "Luna", Especie = "Cachorro", Raca = "Poodle", Porte = "Médio", DataNascimento = DateTime.Now.AddYears(-1), TutorId = tutor1.Id };

            context.Animais.AddRange(animal1, animal2, animal3, animal4);
            await context.SaveChangesAsync();
            var servico1 = new Servico { Nome = "Banho & Tosa Spa", Descricao = "Banho com água morna filtrada, produtos hipoalergênicos e tosa higiênica.", Preco = 79.00m, DuracaoMinutos = 60 };
            var servico2 = new Servico { Nome = "Consulta Veterinária", Descricao = "Check-up clínico geral, avaliação preventiva e prescrição médica.", Preco = 140.00m, DuracaoMinutos = 45 };
            var servico3 = new Servico { Nome = "Hidratação & Tosa da Raça", Descricao = "Máscara botânica restauradora e tosa adaptada ao padrão oficial.", Preco = 109.00m, DuracaoMinutos = 80 };
            var servico4 = new Servico { Nome = "Higienização & Corte de Unhas", Descricao = "Limpeza auricular, corte de unhas e escovação dental preventiva.", Preco = 45.00m, DuracaoMinutos = 30 };

            context.Servicos.AddRange(servico1, servico2, servico3, servico4);
            await context.SaveChangesAsync();
            var prof1 = new Profissional { Nome = "Dra. Mariana Costa", Especialidade = "Clínica Geral & Cirurgia", Telefone = "(11) 98111-2233" };
            var prof2 = new Profissional { Nome = "Carlos Lima", Especialidade = "Tosador Master & Estética", Telefone = "(11) 98222-3344" };
            var prof3 = new Profissional { Nome = "Amanda Souza", Especialidade = "Banhista & Cuidados Felinos", Telefone = "(11) 98333-4455" };

            context.Profissionais.AddRange(prof1, prof2, prof3);
            await context.SaveChangesAsync();
            var agendamento1 = new Agendamento
            {
                AnimalId = animal1.Id,
                ServicoId = servico1.Id,
                ProfissionalId = prof2.Id,
                DataHora = DateTime.Now.AddDays(1).Date.AddHours(10),
                Status = "Confirmado",
                Observacoes = "Pele sensível, usar shampoo de camomila."
            };

            var agendamento2 = new Agendamento
            {
                AnimalId = animal2.Id,
                ServicoId = servico2.Id,
                ProfissionalId = prof1.Id,
                DataHora = DateTime.Now.AddDays(-1).Date.AddHours(14),
                Status = "Concluido",
                Observacoes = "Vacinação anual de rotina."
            };

            context.Agendamentos.AddRange(agendamento1, agendamento2);
            await context.SaveChangesAsync();
            var atendimento1 = new Atendimento
            {
                AgendamentoId = agendamento2.Id,
                DataRealizacao = DateTime.Now.AddDays(-1).Date.AddHours(14).AddMinutes(35),
                Descricao = "Consulta realizada com sucesso. Animal saudável, peso 4.2kg. Aplicada vacina V4 felina e vermífugo.",
                ValorCobrado = 140.00m
            };

            context.Atendimentos.Add(atendimento1);
            await context.SaveChangesAsync();
        }
    }
}

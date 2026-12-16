using GestãoPortuaria.Data;
using GestãoPortuaria.Enum;
using GestãoPortuaria.Models;
using GestãoPortuaria.Repositorio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Repositorio.Implementacoes
{
    public class FuncionarioRepository : IFuncionarioRepository

    {

        private readonly PortoDbContext _context;

        public FuncionarioRepository(PortoDbContext context)
        {
            _context = context;
        }
        public async Task AdicionarFuncionarioAsync(Funcionario funcionario)
        {
            await _context.Funcionario.AddAsync(funcionario);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AtualizarFuncionarioAsync(Funcionario funcionario)
        {
            var funcionarioExiste = await FuncionarioExisteAsync(funcionario.CPF);
            if (!funcionarioExiste)
            {
                return false;
            }

            _context.Funcionario.Update(funcionario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<OperacaoPortuaria?> BuscarOperacaoPortuariaAsync(int id)
        {
            return await _context.OperacaoPortuaria.FindAsync(id);
        }

        public async Task<Funcionario?> BuscarPeloCpf(string cpf)
        {
            return await _context.Funcionario.FirstOrDefaultAsync(f => f.CPF == cpf);
        }

        public async Task<List<Funcionario>> ConsultarFuncionariosPorCargo(CargoFuncionario cargo)
        {
            return await _context.Funcionario
                .Where(funcionario => funcionario.CargoFuncionario == cargo)
                .ToListAsync();
        }

        public async Task<List<OperacaoPortuaria>> ConsultarHistoricoOperacoesPorFuncionario(string cpf)
        {
            return await _context.OperacaoPortuaria.Where(o =>
                o.CpfFuncionario == cpf &&
                (o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.Concluida ||
                 o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.Cancelada)).ToListAsync();
        }

        public async Task<List<OperacaoPortuaria>> ConsultarOperacoesSobResponsabilidade(string cpf)
        {
            return await _context.OperacaoPortuaria.Where(o => o.CpfFuncionario == cpf && o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.EmAndamento).ToListAsync();
        }

        public async Task<bool> FuncionarioExisteAsync(string cpf)
        {
            return await _context.Funcionario.AnyAsync(f => f.CPF == cpf);
        }

        public async Task<List<Funcionario>> IndexAsync()
        {
            return await _context.Funcionario.ToListAsync();
        }

        public async Task<bool> OperacaoPortuariaExiste(int id)
        {
            return await _context.OperacaoPortuaria.AnyAsync(o => o.idOperacaoPortuaria == id);
        }

        public async Task SalvarAlteracoesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> OperacaoPortuariaRelacionadaFuncionario(string cpf)
        {
            return await _context.OperacaoPortuaria.AnyAsync(o => o.CpfFuncionario == cpf);
        }

        public async Task<bool> PossuiOperacoesNaoFinalizadasAsync(string cpf)
        {
            return await _context.OperacaoPortuaria.AnyAsync(o =>
                o.CpfFuncionario == cpf &&
                (o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.AguardandoInicio ||
                 o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.EmAndamento ||
                 o.situacaoOperacaoPortuaria == SituacaoOperacaoPortuaria.Paralisada));
        }
    }
}

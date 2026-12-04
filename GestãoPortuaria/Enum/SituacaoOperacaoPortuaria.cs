namespace GestãoPortuaria.Enum
{
    public enum SituacaoOperacaoPortuaria
    {
        Planejada,          // Programada no plano de operação
        AguardandoInicio,   // Navio atracado, aguardando liberação/preparação
        EmAndamento,        // Movimentando carga ativamente
        Paralisada,         // Interrompida temporariamente (chuva, falha, troca de turno)
        Concluida,          // Movimentação finalizada
        Cancelada          // Operação cancelada
    }
}

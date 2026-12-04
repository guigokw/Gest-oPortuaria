namespace GestãoPortuaria.Enum
{
    public enum SituacaoCarga
    {
        Manifestada,          // Declarada / prevista para chegar
        AguardandoOperacao,   // No porto/navio, aguardando início
        EmMovimentacao,       // Sendo embarcada ou descarregada
        Armazenada,           // Guardada no pátio, silo ou armazém
        AguardandoLiberacao,  // Em análise pela Receita Federal / Anvisa / Mapa
        Bloqueada,            // Retida por pendência fiscal, sanitária ou avaria
        Liberada,             // Autorizada para embarque ou retirada
        Concluida,            // Embarcada no navio ou retirada do terminal
        Cancelada            // Operação cancelada
    }
}

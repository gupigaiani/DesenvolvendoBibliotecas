namespace ReportGenerator
{
    /// <summary>
    /// Interface para geração de relatórios. Define as propriedades e métodos necessários para criar um relatório a partir de uma lista de dicionários.
    /// </summary>
    public interface IReportGenerator
    {
        /// <summary>
        /// Propriedade que representa a entrada de dados para o relatório. Deve ser uma lista de dicionários, onde cada dicionário representa um registro com chaves e valores.
        /// </summary>
        List<Dictionary<string, string>> Input { get; set; }
        /// <summary>
        /// Propriedade que representa o título do relatório. Pode ser definida para fornecer um título descritivo para o relatório gerado.
        /// </summary>
        string Title { get; set; }
        /// <summary>
        /// Propriedade que representa a linha de cabeçalho do relatório. Pode ser definida para fornecer uma descrição ou introdução ao conteúdo do relatório.
        /// </summary>
        string HeadLine { get; set; }
        /// <summary>
        /// Propriedade que representa a linha de rodapé do relatório. Pode ser definida para fornecer informações adicionais ou um resumo ao final do relatório.
        /// </summary>
        string FooterLine { get; set; }
        /// <summary>
        /// Método responsável por gerar o relatório a partir dos dados fornecidos na propriedade Input. O método deve processar os dados, formatar o relatório de acordo com as propriedades Title, HeadLine e FooterLine, e salvar o relatório em um arquivo CSV. O método retorna o caminho completo do arquivo gerado.
        /// </summary>
        /// <returns>O caminho completo do arquivo CSV gerado.</returns>
        string GenerateReport();
    }
}

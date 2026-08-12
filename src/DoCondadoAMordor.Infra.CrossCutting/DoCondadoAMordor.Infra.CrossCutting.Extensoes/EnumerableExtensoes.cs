namespace DoCondadoAMordor.Infra.CrossCutting.Extensoes
{
    public static class EnumerableExtensoes
    {
        /*
         <T>: permite trabalhar com qualquer tipo, como Expedicao, 
        Companhia ou string.
        
        this IEnumerable<T> source: é a coleção que será percorrida. 
        O this transforma o método em uma extensão. Portanto, o this apenas 
        muda a forma de chamar o método, fazendo parecer que ForEach 
        pertence ao IEnumerable<T>
        
        Action<T> action: representa uma ação que recebe um 
        elemento e retorna nada.
        
        foreach: percorre todos os elementos.
        action(element): executa a ação recebida em cada elemento.
        
        Em resumo: o método percorre um IEnumerable<T> e executa a mesma 
        ação para cada elemento. Ele não altera a coleção por conta própria; 
        quem determina o que será feito é a Action<T> recebida.
         */
        public static void ForEach<T>(this IEnumerable<T> fonte, Action<T> acao)
        {
            foreach (var elemento in fonte)
                acao(elemento);
        }
    }
}

namespace GestaoFuncionario.Repository;

public sealed class EmailJaCadastradoException(string message, Exception innerException)
    : Exception(message, innerException);

using api_rest.Communication;
using api_rest.Domain.Models;

namespace api_rest.Domain.Communication;

public class SaveAuthorResponse : BaseResponse
{
    public Author? Author { get; private set; }

    private SaveAuthorResponse(bool success, string message, Author? author) : base(success, message)
    {
        Author = author;
    }

    /// <summary>
    /// Cria uma resposta de sucesso.
    /// </summary>
    public SaveAuthorResponse(Author author) : this(true, string.Empty, author) { }

    /// <summary>
    /// Cria uma resposta de erro.
    /// </summary>
    public SaveAuthorResponse(string message) : this(false, message, null) { }
}
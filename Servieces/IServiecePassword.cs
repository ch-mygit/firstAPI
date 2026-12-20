using Microsoft.AspNetCore.Mvc;

namespace Services
{
    public interface IServiecePassword
    {
        int Post([FromBody] string value);
    }
}
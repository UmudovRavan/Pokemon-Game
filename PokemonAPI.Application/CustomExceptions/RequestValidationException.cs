using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonAPI.Application.CustomExceptions
{
    public class RequestValidationException : Exception
    {
        public RequestValidationException(string message) : base(message) { }
        public RequestValidationException(string message, Exception innerException) : base(message, innerException) { }
        public RequestValidationException() : base("Request validation failed.")
        {
        }
    }
}

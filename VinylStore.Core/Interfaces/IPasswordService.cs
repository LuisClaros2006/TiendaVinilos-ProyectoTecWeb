using System;
using System.Collections.Generic;
using System.Text;

namespace VinylStore.Core.Interfaces
{
    public interface IPasswordService
    {
        string Hash(string password);

        bool Verify(string storedHash, string password);
    }
}

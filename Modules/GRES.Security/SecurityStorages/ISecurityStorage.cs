using System;
using GRES.Security.SecurityStorages;

namespace GRES.Security.SecurityStorages;

public interface ISecurityStorage
{
    void Save(string app, in SecretCredential credential);
    SecretCredential? Get(string app);

    void Delete(string app);
}

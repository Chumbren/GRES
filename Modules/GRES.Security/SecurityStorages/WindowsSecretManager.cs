using System;
using WindowsCredentialManagerAPI;

namespace GRES.Security.SecurityStorages;

public class WindowsSecretManager : ISecurityStorage
{
    public SecretCredential? Get(string app)
    {
        SecretCredential? result = null;
        using var credential = WindowsCredentialManager.GetSecureCredential(app);
        if(credential != null)
        {
            result = new(credential.Username, credential.Password.ToString() 
            ?? throw new ArgumentNullException(nameof(app), "Секрет имеет пустое значение"));
        }
        return result;
    }

    public void Save(string app, in SecretCredential credential)
    {
        WindowsCredentialManager.SaveCredential(app, credential.Username, credential.Secret);
    }

    public void Delete(string app)
    {
        WindowsCredentialManager.DeleteCredential(app);
    }
}

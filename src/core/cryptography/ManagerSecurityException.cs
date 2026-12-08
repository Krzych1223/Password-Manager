namespace Password_Manager.core.cryptography;
[Serializable]
public class ManagerSecurityException : Exception
{
    public ManagerSecurityException ()
    {}

    public ManagerSecurityException(string message) 
        : base(message)
    {}

    public ManagerSecurityException(string message, Exception innerException)
        : base (message, innerException)
    {}    
}
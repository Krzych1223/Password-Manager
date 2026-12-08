using System.Diagnostics;
using Password_Manager.core;
using Password_Manager.core.cryptography;
using Password_Manager.core.io;

namespace Password_Manager;

public static class MainClass
{
    public static void Main()
    {
        DirectoryActions d = new DirectoryActions();
        
        d.CdUp(3).Cd("test_vaults");
        Console.WriteLine(d.Wd());
        byte[] correctPassword =   "testtest1234141#"u8.ToArray();
        byte[] incorrectPassword = "testtest1234142"u8.ToArray();
        string filePath = "key.txt";
        
        
        Vault v = Vault.Open("aes.vlt", filePath);
        //Vault v = Vault.Create("chacha", correctPassword, cipher: "ChaCha20", isLocked: true, lockLimit: 5, lockTimeMinutes: 30);
        //Vault v = Vault.Open("chacha.vlt", incorrectPassword);
        //v.AddEntry(new Vault.Entry("label1", "admin", "adminadmin1234"u8.ToArray(), false, 1));
        //v.Export();
        //v.ChangeMasterPassword(incorrectPassword);
        //v.TruncateLogs();
    }

    private static void Select(Vault v, long id)
    {
        Vault.Entry? entry = v.GetEntryById(id, true);
        if (entry == null)
        {
            Console.WriteLine("No entry found");
        }
        else 
        {
            Console.WriteLine("Found entry");
            Console.WriteLine(entry.GetLabel());
            Console.WriteLine(entry.GetLogin());
            Console.WriteLine(Utils.ByteArrayToString(entry.GetPassword()));
            Console.WriteLine(entry.GetCategoryId());
            Console.WriteLine(entry.GetCategory());
        }
    }

    private static void SelectAll(Vault v)
    {
        int id = 1;
        Vault.Entry? entry;
        do
        {
            entry = v.GetEntryById(id++, true);
            if (entry == null)
            {
                Console.WriteLine("No entry found");
            }
            else
            {
                Console.WriteLine("Found entry");
                Console.WriteLine(entry.GetLabel());
                Console.WriteLine(entry.GetLogin());
                Console.WriteLine(Utils.ByteArrayToString(entry.GetPassword()));
                Console.WriteLine(entry.GetCategoryId());
                Console.WriteLine(entry.GetCategory());
            }
            Console.WriteLine("----------------");
        } while (entry != null);
    }
}
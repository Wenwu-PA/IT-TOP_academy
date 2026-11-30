using System;
using System.Net;
using System.IO;

var credentials = new NetworkCredential(
    "953f9c36c3e04a838240173f5d616e3f",
    "74LcuXxh4Z45NTrKiVQF3EJxX0adgF3M");

string url = "ftp://eu-central-1.sftpcloud.io/";

while (true)
{
    Console.WriteLine("\n1. Список файлов");
    Console.WriteLine("2. Добавить файл");
    Console.WriteLine("3. Удалить файл");
    Console.WriteLine("0. Выход");

    string choice = Console.ReadLine();

    if (choice == "0") break;

    string method = "";
    string name = "";

    switch (choice)
    {
        case "1":
            method = WebRequestMethods.Ftp.ListDirectoryDetails;
            break;
        case "2":
            method = WebRequestMethods.Ftp.UploadFile;
            break;
        case "3":
            method = WebRequestMethods.Ftp.DeleteFile;
            break;
        default:
            continue;
    }

    if (choice != "1")
    {
        Console.Write("Имя файла: ");
        name = Console.ReadLine();
    }

    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url + name);
    request.Credentials = credentials;
    request.Method = method;

    try
    {
        if (choice == "2")
        {
            using var file = File.OpenRead(name);
            using var stream = request.GetRequestStream();
            file.CopyTo(stream);
        }

        using var response = request.GetResponse();

        if (choice == "1")
        {
            using var reader = new StreamReader(response.GetResponseStream());
            while (!reader.EndOfStream)
            {
                string[] parts = reader.ReadLine().Split(
                    ' ', 9, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 9 && parts[0].StartsWith("-"))
                {
                    Console.WriteLine($"{parts[8]} — {parts[4]} байт");
                }
            }
        }
        else
        {
            Console.WriteLine("Готово");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
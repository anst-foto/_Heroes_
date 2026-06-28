using System;

namespace Heroes.Config.Exceptions;

public class FileConfigurationException : Exception
{
    private static readonly string Message = "Ошибка с файлом конфигурации";
    
    public FileConfigurationException(Exception? innerException) 
        : base(Message, innerException) {}
}
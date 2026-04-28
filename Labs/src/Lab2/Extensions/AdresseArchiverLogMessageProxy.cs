using Itmo.ObjectOrientedProgramming.Lab2.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Extensions;

public class AdresseArchiverLogMessageProxy : IAddresse
{
    private readonly AddresseArchiver _addressArchiver;

    private readonly IArchive _archive;

    public int SaveAndLogMessageCallCount { get; private set; } = 0;

    public Importance Importance { get; private set; } = new Importance.Low();

    public AdresseArchiverLogMessageProxy(AddresseArchiver addressArchiver, IArchive archive)
    {
        _addressArchiver = addressArchiver;
        _archive = archive;
    }

    public void SendMessage(Message message)
    {
        if (message.Importance >= _addressArchiver.Importance)
        {
            _archive.SaveMessage(message);

            var logger = new WriteLogMessage(message);
            logger.LogMessage();

            SaveAndLogMessageCallCount++;
        }
    }

    public void SetImportance(Importance importance)
    {
        Importance = importance;
    }
}
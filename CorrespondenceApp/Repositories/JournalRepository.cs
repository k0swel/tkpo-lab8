namespace CorrespondenceApp.Repositories;

public sealed class JournalRepository
{
    private readonly Dictionary<int, RegistrationJournal> _journals = new();

    public bool Add(RegistrationJournal journal)
        => journal.Number > 0 && InputReader.IsValidText(journal.Name) &&
           _journals.TryAdd(journal.Number, journal);

    public RegistrationJournal? GetByNumber(int number)
        => _journals.TryGetValue(number, out var journal) ? journal : null;

    public IReadOnlyList<RegistrationJournal> GetAll()
        => _journals.Values.OrderBy(j => j.Number).ToList();

    public bool Remove(int number) => _journals.Remove(number);
}

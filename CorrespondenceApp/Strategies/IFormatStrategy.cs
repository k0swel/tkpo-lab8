namespace CorrespondenceApp.Strategies;
public interface IFormatStrategy
{
    string Name { get; }
    string Format(Correspondence[] items);
}

using Cysharp.Threading.Tasks;

public interface IHideableCatchHandler
{
    UniTask PrepareForCatchAsync();
}
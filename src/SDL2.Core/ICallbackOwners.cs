namespace Janset.SDL2;

/// <summary>
/// What a function that closes a device or destroys a window sees of a table: it asks for the entry before SDL can give the number to another
/// device, and removes it when SDL no longer calls.
/// </summary>
internal interface ICallbackOwners
{
    public nint NumberOf(nint owner);

    public void Remove(nint number);
}

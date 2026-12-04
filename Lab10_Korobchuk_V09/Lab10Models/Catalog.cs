namespace Lab10Models;

public class Catalog<T> where T : IEntry
{
    private readonly List<T> _items = new List<T>();

    public int Count
    {
        get { return _items.Count; }
    }

    public void Add(T item)
    {
        _items.Add(item);
    }

    public T GetAt(int index)
    {
        return _items[index];
    }

    public bool ContainsCode(string code)
    {
        foreach (T item in _items)
        {
            if (item.Code == code)
            {
                return true;
            }
        }

        return false;
    }

    public void PrintAll()
    {
        foreach (T item in _items)
        {
            Console.WriteLine(item.GetInfo());
        }
    }

    //10. Додаткове завдання Варіант А. Вилучення запису з каталогу
    public bool RemoveByCode(string code)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Code == code)
            {
                _items.RemoveAt(i);
                return true;
            }
        }

        return false;
    }
}

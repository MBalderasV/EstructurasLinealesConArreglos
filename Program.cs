using System;
using System.Text;
using System.Collections.Generic;

namespace Ejemplos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ejemplo de pila (stack)
            var pila = new ArrayStack<int>();
            pila.Push(10);
            pila.Push(20);
            pila.Push(30);

            Console.WriteLine(pila);                     // Top -> 30, 20, 10
            Console.WriteLine($"Peek pila: {pila.Peek()}"); // Peek pila: 30
            Console.WriteLine($"Pop pila: {pila.Pop()}");   // Pop pila: 30
            Console.WriteLine(pila);                     // Top -> 20, 10
            Console.WriteLine($"Count pila: {pila.Count}"); // Count pila: 2
            Console.WriteLine($"IsEmpty pila: {pila.IsEmpty}"); // IsEmpty pila: False

            pila.Pop();
            pila.Pop();
            Console.WriteLine($"IsEmpty pila después de pops: {pila.IsEmpty}"); // True

            Console.WriteLine(); // separador

            // Ejemplo de cola (queue)
            var cola = new ArrayQueue<string>();
            cola.Enqueue("uno");
            cola.Enqueue("dos");
            cola.Enqueue("tres");
            cola.Enqueue("cuatro");

            Console.WriteLine(cola);                        // Front -> uno, dos, tres, cuatro
            Console.WriteLine($"Peek cola: {cola.Peek()}");   // Peek cola: uno
            Console.WriteLine($"Dequeue: {cola.Dequeue()}");  // Dequeue: uno
            Console.WriteLine(cola);                        // Front -> dos, tres, cuatro
            Console.WriteLine($"Count cola: {cola.Count}");   // Count cola: 3
            Console.WriteLine($"IsEmpty cola: {cola.IsEmpty}"); // IsEmpty cola: False

            cola.Dequeue();
            cola.Dequeue();
            cola.Dequeue();
            Console.WriteLine($"IsEmpty cola después de dequeues: {cola.IsEmpty}"); // True

            Console.WriteLine(); // separador

            // Ejemplo de lista (lista dinámica basada en array)
            var lista = new ArrayList<int>();
            lista.Add(5);
            lista.Add(10);
            lista.Add(15);
            lista.Add(20);

            Console.WriteLine(lista); // [5, 10, 15, 20]
            lista.Insert(2, 12);      // inserta antes del índice 2
            Console.WriteLine(lista); // [5, 10, 12, 15, 20]
            Console.WriteLine($"IndexOf 15: {lista.IndexOf(15)}"); // 3
            Console.WriteLine($"Contains 7: {lista.Contains(7)}"); // False

            lista.Remove(10);         // elimina por valor
            Console.WriteLine(lista); // [5, 12, 15, 20]

            var removed = lista.RemoveAt(1); // elimina en índice 1
            Console.WriteLine($"Removed: {removed}");
            Console.WriteLine(lista); // [5, 15, 20]

            Console.WriteLine($"lista[1] = {lista[1]}"); // 15
            lista[1] = 17;
            Console.WriteLine(lista); // [5, 17, 20]

            Console.WriteLine($"Count lista: {lista.Count}");
            lista.Clear();
            Console.WriteLine($"IsEmpty lista: {lista.IsEmpty}"); // True

            // Mantener la consola abierta en Visual Studio
            Console.WriteLine("Pulsa una tecla para salir...");
            Console.ReadKey();
        }
    }

    internal class ArrayStack<T>
    {
        private T[] _items;
        private int _count;

        public ArrayStack(int capacity = 4)
        {
            if (capacity < 1) capacity = 4;
            _items = new T[capacity];
            _count = 0;
        }

        public int Count => _count;
        public bool IsEmpty => _count == 0;

        public void Push(T item)
        {
            if (_count == _items.Length) Resize(_items.Length * 2);
            _items[_count++] = item;
        }

        public T Pop()
        {
            if (IsEmpty) throw new InvalidOperationException("La pila está vacía.");
            T item = _items[--_count];
            _items[_count] = default(T); // liberar referencia
            if (_count > 0 && _count <= _items.Length / 4) Resize(_items.Length / 2);
            return item;
        }

        public T Peek()
        {
            if (IsEmpty) throw new InvalidOperationException("La pila está vacía.");
            return _items[_count - 1];
        }

        private void Resize(int newSize)
        {
            if (newSize < 4) newSize = 4;
            var nuevo = new T[newSize];
            Array.Copy(_items, nuevo, _count);
            _items = nuevo;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("Top -> ");
            for (int i = _count - 1; i >= 0; i--)
            {
                sb.Append(_items[i]);
                if (i > 0) sb.Append(", ");
            }
            return sb.ToString();
        }
    }

    internal class ArrayQueue<T>
    {
        private T[] _items;
        private int _head; // índice del primer elemento
        private int _tail; // índice donde se insertará el siguiente elemento
        private int _count;

        public ArrayQueue(int capacity = 4)
        {
            if (capacity < 1) capacity = 4;
            _items = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        public int Count => _count;
        public bool IsEmpty => _count == 0;

        public void Enqueue(T item)
        {
            if (_count == _items.Length) Resize(_items.Length * 2);
            _items[_tail] = item;
            _tail = (_tail + 1) % _items.Length;
            _count++;
        }

        public T Dequeue()
        {
            if (IsEmpty) throw new InvalidOperationException("La cola está vacía.");
            T item = _items[_head];
            _items[_head] = default(T); // liberar referencia
            _head = (_head + 1) % _items.Length;
            _count--;
            if (_count > 0 && _count <= _items.Length / 4) Resize(_items.Length / 2);
            return item;
        }

        public T Peek()
        {
            if (IsEmpty) throw new InvalidOperationException("La cola está vacía.");
            return _items[_head];
        }

        private void Resize(int newSize)
        {
            if (newSize < 4) newSize = 4;
            var nuevo = new T[newSize];
            for (int i = 0; i < _count; i++)
            {
                nuevo[i] = _items[(_head + i) % _items.Length];
            }
            _items = nuevo;
            _head = 0;
            _tail = _count % _items.Length;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("Front -> ");
            for (int i = 0; i < _count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(_items[(_head + i) % _items.Length]);
            }
            return sb.ToString();
        }
    }

    internal class ArrayList<T>
    {
        private T[] _items;
        private int _count;

        public ArrayList(int capacity = 4)
        {
            if (capacity < 1) capacity = 4;
            _items = new T[capacity];
            _count = 0;
        }

        public int Count => _count;
        public bool IsEmpty => _count == 0;

        public void Add(T item)
        {
            if (_count == _items.Length) Resize(_items.Length * 2);
            _items[_count++] = item;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count) throw new ArgumentOutOfRangeException(nameof(index));
            if (_count == _items.Length) Resize(_items.Length * 2);
            if (index < _count)
            {
                Array.Copy(_items, index, _items, index + 1, _count - index);
            }
            _items[index] = item;
            _count++;
        }

        public T RemoveAt(int index)
        {
            if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException(nameof(index));
            T item = _items[index];
            int move = _count - index - 1;
            if (move > 0)
            {
                Array.Copy(_items, index + 1, _items, index, move);
            }
            _items[--_count] = default(T); // liberar referencia
            if (_count > 0 && _count <= _items.Length / 4) Resize(_items.Length / 2);
            return item;
        }

        public bool Remove(T item)
        {
            int idx = IndexOf(item);
            if (idx < 0) return false;
            RemoveAt(idx);
            return true;
        }

        public int IndexOf(T item)
        {
            var comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < _count; i++)
            {
                if (comparer.Equals(_items[i], item)) return i;
            }
            return -1;
        }

        public bool Contains(T item) => IndexOf(item) >= 0;

        public void Clear()
        {
            for (int i = 0; i < _count; i++) _items[i] = default(T);
            _count = 0;
            // opcional: reducir capacidad al mínimo
            _items = new T[4];
        }

        public T[] ToArray()
        {
            var result = new T[_count];
            Array.Copy(_items, result, _count);
            return result;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException(nameof(index));
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException(nameof(index));
                _items[index] = value;
            }
        }

        private void Resize(int newSize)
        {
            if (newSize < 4) newSize = 4;
            var nuevo = new T[newSize];
            Array.Copy(_items, nuevo, _count);
            _items = nuevo;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < _count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(_items[i]);
            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}

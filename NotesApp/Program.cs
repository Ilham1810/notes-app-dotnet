using System.Text.Json;

string filePath = "notes.json";
List<Note> notes = new List<Note>();

if (File.Exists(filePath))
{
    string json = File.ReadAllText(filePath);
    notes = JsonSerializer.Deserialize<List<Note>>(json) ?? new List<Note>();
}

void SaveNotes()
{
    string json = JsonSerializer.Serialize(
        notes,
        new JsonSerializerOptions { WriteIndented = true }
    );

    File.WriteAllText(filePath, json);
}

while (true)
{
    Console.Clear();
    Console.WriteLine("=== NOTES APP ===");
    Console.WriteLine("1. Lihat Notes");
    Console.WriteLine("2. Tambah Note");
    Console.WriteLine("3. Hapus Note");
    Console.WriteLine("4. Keluar");
    Console.Write("Pilih menu: ");

    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Clear();
        Console.WriteLine("=== DAFTAR NOTES ===");

        if (notes.Count == 0)
        {
            Console.WriteLine("Belum ada notes.");
        }
        else
        {
            for (int i = 0; i < notes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {notes[i].Title}");
                Console.WriteLine($"   {notes[i].Content}");
                Console.WriteLine();
            }
        }

        Console.WriteLine("Tekan ENTER untuk kembali...");
        Console.ReadLine();
    }
    else if (pilihan == "2")
    {
        Console.Clear();

        Console.Write("Judul note: ");
        string title = Console.ReadLine();

        Console.Write("Isi note: ");
        string content = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(content))
        {
            Note newNote = new Note(title, content);
            notes.Add(newNote);
            SaveNotes();

            Console.WriteLine("Note berhasil ditambahkan!");
        }
        else
        {
            Console.WriteLine("Judul dan isi note tidak boleh kosong.");
        }

        Console.WriteLine("Tekan ENTER untuk kembali...");
        Console.ReadLine();
    }
    else if (pilihan == "3")
    {
        Console.Clear();
        Console.WriteLine("=== HAPUS NOTE ===");

        if (notes.Count == 0)
        {
            Console.WriteLine("Belum ada notes untuk dihapus.");
        }
        else
        {
            for (int i = 0; i < notes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {notes[i].Title}");
            }

            Console.Write("Pilih nomor note yang mau dihapus: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int index))
            {
                if (index >= 1 && index <= notes.Count)
                {
                    notes.RemoveAt(index - 1);
                    SaveNotes();

                    Console.WriteLine("Note berhasil dihapus!");
                }
                else
                {
                    Console.WriteLine("Nomor tidak valid.");
                }
            }
            else
            {
                Console.WriteLine("Input harus angka.");
            }
        }

        Console.WriteLine("Tekan ENTER untuk kembali...");
        Console.ReadLine();
    }
    else if (pilihan == "4")
    {
        Console.WriteLine("Keluar dari aplikasi...");
        break;
    }
    else
    {
        Console.WriteLine("Menu tidak valid.");
        Console.WriteLine("Tekan ENTER untuk kembali...");
        Console.ReadLine();
    }
}
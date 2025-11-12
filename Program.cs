using ImGuiNET;
using System.Text;

partial class Program
{
    public string inputMessage = "";
    public string inputWord = "";
    public string outputMessage = "";
    public string name;
    public int key = 0;


    private readonly Encryptor encryptor = new Encryptor();
    private readonly Decryptor decryptor = new Decryptor();

    protected override void Render()
    {
        ImGui.Begin("Квадрат Виженера");

        if (ImGui.Button("Закрыть")) Close();
        ImGui.SameLine();
        if (ImGui.Button("Зашифровать"))
        {
            outputMessage = encryptor.Execute(inputMessage,key,inputWord);
            name = "Зашифрованное сообщение:"; 
        }
        ImGui.SameLine();
        if (ImGui.Button("Расшифровать"))
        {
            outputMessage = decryptor.Execute(inputMessage,key,inputWord);
            name = "Расшифрованное сообщение:";
        }
        
        ImGui.InputInt("Введите ключ", ref key);
        ImGui.InputText("Введите ключевое слово", ref inputWord, 1024);
        ImGui.PushItemWidth(-1);
        
        ImGui.Text("Введите сообщение");
        ImGui.InputTextMultiline("Введите сообщение", ref inputMessage, 8192, new System.Numerics.Vector2(-1, 120),
            ImGuiInputTextFlags.AllowTabInput);
        ImGui.PopItemWidth();
        ImGui.Text($"{name}");

        ImGui.PushItemWidth(-1);
        var flags = ImGuiInputTextFlags.ReadOnly;
        ImGui.InputTextMultiline("##output", ref outputMessage, 16384, new System.Numerics.Vector2(-1, 120), flags);
        ImGui.PopItemWidth();

        if (ImGui.Button("Копировать результат"))
        {
            ImGui.SetClipboardText(outputMessage ?? "");
        }
        ImGui.End();
    }
}
public class Alfavit
{
    private string alfavit = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    public int IndexOf(char c)
    {
        c = char.ToLowerInvariant(c);
        return alfavit.IndexOf(c);
    }
    public char[,] Create(int offsetStep)
    {
        char[,] matrix = new char[alfavit.Length + 1, alfavit.Length + 1];

        matrix[0, 0] = ' ';
        for (int j = 1; j <= alfavit.Length; j++)
            matrix[0, j] = alfavit[j - 1];

        for (int i = 1; i <= alfavit.Length; i++)
            matrix[i, 0] = alfavit[i - 1];

        for (int i = 1; i <= alfavit.Length; i++)
        {
            for (int j = 1; j <= alfavit.Length; j++)
            {
                int idx = (j - 1 + ((i - 1) * offsetStep) % alfavit.Length) % alfavit.Length;
                matrix[i, j] = alfavit[idx];
            }
        }
        return matrix;
    }  
}
public class Encryptor
{
    public readonly Alfavit alfavit = new Alfavit();
        public string Execute(string message,int offsetStep, string word)
    {
        var result = new StringBuilder(message.Length);
        char[,] matrix = alfavit.Create(offsetStep);
        int keyIndex = 0;
        for (int i = 0; i < message.Length; i++)
        {
            if (message[i] == ' ')
            {
                result.Append(' ');
                continue;
            }

            int rowIndex = alfavit.IndexOf(message[i]);
            if (rowIndex < 0)
            {
                result.Append(message[i]);
                continue;
            }
            int matrixRow = rowIndex + 1;

            char k = word[keyIndex % word.Length];
            keyIndex++;

            int colIndex = alfavit.IndexOf(k);
            if (colIndex < 0)colIndex = 0;
        
            int matrixCol = colIndex + 1;

            char cipherChar = matrix[matrixRow, matrixCol];
            result.Append(cipherChar);
        }
        return result.ToString();
    }
}

public class Decryptor
{
    public readonly Alfavit alfavit = new Alfavit();
    public string Execute(string message, int offsetStep, string word)
    {
        var result = new StringBuilder(message.Length);
        char[,] matrix = alfavit.Create(offsetStep);
        int keyIndex = 0;
        for (int i = 0; i < message.Length; i++)
        {
            if (message[i] == ' ')
            {
                result.Append(' ');
                continue;
            }

            int rowIndex = alfavit.IndexOf(message[i]);
            if (rowIndex < 0)
            {
                result.Append(message[i]);
                continue;
            }
            char k = word[keyIndex % word.Length];
            keyIndex++;

            int colIndex = alfavit.IndexOf(k);
            if (colIndex < 0) colIndex = 0; 
            int matrixCol = colIndex + 1;   

            
            bool isUpper = char.IsUpper(message[i]);
            char chLower = char.ToLowerInvariant(message[i]);

            int rows = matrix.GetLength(0);
            int foundRow = -1;
            for (int r = 1; r < rows; r++)
            {
                if (matrix[r, matrixCol] == chLower)
                {
                    foundRow = r;
                    break;
                }
            }

            char cipherChar = matrix[foundRow,0];
            result.Append(cipherChar);
        }

        return result.ToString();
    }
}

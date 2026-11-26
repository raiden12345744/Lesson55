using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Lesson55.Extentions
{
    internal static class JsonHelper<T>
    {
        private static readonly string _path =
    "C:\\Users\\student\\Desktop\\Study55\\=Lesson55\\Lesson55\\Data";
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            PropertyNameCaseInsensitive = true,
        };
        public async static Task WriteInJson(T entity)
        {
            await using FileStream stream = File.Create(_path);

            await JsonSerializer.SerializeAsync(stream, entity, _options);
        }


        ///////
    }
}

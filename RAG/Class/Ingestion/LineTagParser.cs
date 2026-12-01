using System.Text.RegularExpressions;
using RAG.Class.Constants;

namespace RAG.Class.Ingestion
{
    /// <summary>Giá trị các thẻ tiền tố của một dòng corpus; <c>null</c> khi dòng không gắn thẻ đó.</summary>
    public sealed record LineTagValues(string? Stage = null,
                                       string? FactId = null,
                                       string? ClaimId = null,
                                       string? UnlockKey = null);

    /// <summary>
    /// Bóc các thẻ <c>[tên:giá_trị]</c> đứng liền nhau ở đầu một dòng, theo BẤT KỲ thứ tự nào.
    /// <para>
    /// Tách khỏi <see cref="LineChunker"/> vì đây là việc của riêng cú pháp thẻ, và chunker đã có đủ trách nhiệm với
    /// công thức sinh mã chunk. Cú pháp là GIAO THỨC với corpus: lệch một ký tự là một dòng lặng lẽ giữ nguyên tiền tố
    /// trong nội dung nhúng, không ném lỗi nào cả. Vì vậy bộ đọc chỉ nhận tên nằm trong <see cref="LineTags.All"/>;
    /// một thẻ lạ dừng việc bóc và được giữ nguyên trong nội dung, thay vì bị nuốt mất.
    /// </para>
    /// <para>
    /// <c>giá_trị</c> chỉ nhận chữ, số, gạch dưới và gạch ngang — đủ cho mã stage (<c>2</c>), mã sự thật
    /// (<c>F-T-13</c>), mã nhận định (<c>C-03</c>) và tên khóa mở (<c>jack-gio</c>). Thẻ lặp lại trong một dòng thì
    /// thẻ SAU thắng — một dòng vì vậy chỉ mang được MỘT khóa mở; cần hai điều kiện cùng lúc thì khai khóa phụ thuộc
    /// (<see cref="RAG.Class.Constants.FrontMatterFields.UnlockRequiresPrefix"/>).
    /// </para>
    /// </summary>
    public static class LineTagParser
    {
        private const string NameGroup = "name";
        private const string ValueGroup = "value";

        private static readonly Regex Prefix = new(
            $@"^\[(?<{NameGroup}>{string.Join("|", LineTags.All.Select(Regex.Escape))}):(?<{ValueGroup}>[a-zA-Z0-9_\-]+)\]\s*",
            RegexOptions.Compiled);

        /// <param name="line">Dòng đã cắt khoảng trắng hai đầu.</param>
        /// <param name="content">Nội dung còn lại sau khi bóc hết thẻ ở đầu dòng.</param>
        public static LineTagValues Parse(string line, out string content)
        {
            string? stage = null;
            string? factId = null;
            string? claimId = null;
            string? unlockKey = null;

            var rest = line;

            for (var match = Prefix.Match(rest); match.Success; match = Prefix.Match(rest))
            {
                var value = match.Groups[ValueGroup].Value;

                switch (match.Groups[NameGroup].Value)
                {
                    case LineTags.Stage:
                        stage = value;
                        break;
                    case LineTags.Fact:
                        factId = value;
                        break;
                    case LineTags.Claim:
                        claimId = value;
                        break;
                    case LineTags.Unlock:
                        unlockKey = value;
                        break;
                }

                rest = rest[match.Length..];
            }

            content = rest;

            return new LineTagValues(stage, factId, claimId, unlockKey);
        }
    }
}

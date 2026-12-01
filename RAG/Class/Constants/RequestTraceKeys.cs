namespace RAG.Class.Constants
{
    /// <summary>
    /// Tên các khóa scope của log truy vết request. Là hằng vì chúng là TÊN TRƯỜNG trong log structured: người
    /// vận hành lọc theo đúng tên này (<c>RequestId = "..."</c>), đổi một chữ là mọi truy vấn lọc log cũ hỏng.
    /// </summary>
    public static class RequestTraceKeys
    {
        /// <summary>
        /// Scope mang mã request, có mặt trên MỌI dòng log sinh ra trong request đó. Là message template chứ không
        /// phải từ điển: formatter console in scope bằng <c>ToString()</c>, và chỉ template mới vừa in ra
        /// <c>Req:abc</c> vừa giữ trường structured <c>ReqId</c> cho formatter JSON.
        /// </summary>
        /// <para>
        /// Tên trường là <c>ReqId</c> chứ không phải <c>RequestId</c>: ASP.NET đã dùng <c>RequestId</c> cho mã nội bộ
        /// của nó trong scope hosting, và hai trường cùng tên mang hai giá trị khác nhau là cách chắc chắn nhất để
        /// người đọc log lọc nhầm.
        /// </para>
        public const string RequestIdScope = "Req:{ReqId}";

        /// <summary>Scope mang tên NPC đang được hỏi, có mặt trên mọi dòng log của đường trả lời.</summary>
        public const string NpcScope = "Npc:{Npc}";

        /// <summary>Trường thêm vào MỌI ProblemDetails (kể cả lỗi 400 validate) để client đọc được mã request từ thân lỗi.</summary>
        public const string ProblemDetailsField = "requestId";

        /// <summary>
        /// Ký tự đặc biệt được phép trong mã request do client gửi lên (ngoài chữ và số ASCII). Mã đi thẳng vào log
        /// và header response, nên mọi ký tự khác — xuống dòng, khoảng trắng, ký tự điều khiển — đều bị từ chối để
        /// client không giả được một dòng log.
        /// </summary>
        public const string AllowedRequestIdPunctuation = "-_.:";
    }
}

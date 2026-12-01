// =====================================================================================
// graphrag/neo4j-load.cypher  -  du lieu do thi, sinh tu graphrag/*.json.
//
// KHONG SUA FILE NAY BANG TAY. Nguon su that la ontology.json / entities.json /
// relationships.json; file nay chi la mot cach dua chung len Neo4j khi khong chay app.
// Duong con lai la POST /api/graph/load, va no con ghi ca phan quyen NPC.
//
//     cypher-shell -a <uri> -u <user> -p <pass> -f neo4j-load.cypher
//
// MERGE-only: chay lai bao nhieu lan cung ra mot ket qua, va khong xoa gi. Doi lai, mot
// canh da go khoi file nguon van con trong DB cho toi khi co nguoi xoa tay.
//
// Chay truoc neo4j-init.cypher. Neu database dang co do thi cu cua mot ban khac, xoa
// sach truoc - chi du lieu, schema khong bi anh huong:
//     MATCH (n) DETACH DELETE n;
// mo_khoa tren node va canh: khoa mo cua cac dong nguon (the [mo:...] trong corpus), chi de
// tra cuu. App KHONG loc theo thuoc tinh nay; no loc theo nguon_chunk + tap ma chua mo khoa.
// =====================================================================================

// ---------- 180 thuc the ----------

UNWIND [
  {ten: "Tham vọng", props: {nguon_chunk: ["21_brad#L3"], mo_khoa: []}},
  {ten: "Lạc quan", props: {nguon_chunk: ["21_brad#L3"], mo_khoa: []}},
  {ten: "Không dễ mất kiểm soát", props: {nguon_chunk: ["21_brad#L4"], mo_khoa: []}},
  {ten: "Thuận tay phải", props: {nguon_chunk: ["21_brad#L5"], mo_khoa: []}},
  {ten: "Thuận tay trái", props: {nguon_chunk: ["41_margaret#L3"], mo_khoa: ["margaret-tay-trai"]}},
  {ten: "Nghiện rượu", props: {nguon_chunk: ["41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"]}},
  {ten: "Nồng độ cồn cao", props: {nguon_chunk: ["12_edward#L5", "12_edward#L11"], mo_khoa: []}},
  {ten: "Say đến gần như bất tỉnh", props: {nguon_chunk: ["12_edward#L11"], mo_khoa: []}},
  {ten: "Dấu ẩu đả", props: {nguon_chunk: ["12_edward#L3"], mo_khoa: []}},
  {ten: "Kỳ dị", props: {nguon_chunk: ["30_tin-don-khu-pho#L3"], mo_khoa: []}},
  {ten: "Quá khứ khó khăn", props: {nguon_chunk: ["21_brad#L8"], mo_khoa: []}},
  {ten: "Từng tự làm đau mình trước khi gặp Chris", props: {nguon_chunk: ["21_brad#L8"], mo_khoa: []}},
  {ten: "Vết như bị cạy từ bên ngoài", props: {nguon_chunk: ["11_michael#L5"], mo_khoa: []}},
  {ten: "Vết mờ giống vết găng tay", props: {nguon_chunk: ["12_edward#L13"], mo_khoa: []}},
  {ten: "Rõ và gọn bất thường", props: {nguon_chunk: ["12_edward#L9"], mo_khoa: []}},
  {ten: "Chạy nhanh khoảng 30 phút", props: {nguon_chunk: ["41_margaret#L16"], mo_khoa: ["margaret-dong-ho"]}},
  {ten: "Thích chụp ảnh", props: {nguon_chunk: ["40_johny#L3", "41_margaret#L8"], mo_khoa: ["johny-anh", "margaret-gia-dinh"]}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:DacDiem
SET e += row.props;

UNWIND [
  {ten: "Ngôi nhà nạn nhân", props: {nguon_chunk: ["00_boi-canh-chung#L1", "10_james#L4", "11_michael#L4", "12_edward#L12", "12_edward#L13", "20_wills#L1", "22_jack#L3", "22_jack#L4", "40_johny#L3", "40_johny#L9"], mo_khoa: ["jack-anh", "jack-gio", "johny-anh"], bi_danh: ["nhà của Chris và Danie", "nhà Chris", "hiện trường"]}},
  {ten: "Nhà của Wills", props: {nguon_chunk: ["20_wills#L1"], mo_khoa: [], bi_danh: ["nhà bên cạnh nhà Chris"]}},
  {ten: "Khu phố", props: {nguon_chunk: ["00_boi-canh-chung#L1", "30_tin-don-khu-pho#L1"], mo_khoa: []}},
  {ten: "Tiệm sửa xe của Jack", props: {nguon_chunk: ["22_jack#L2", "22_jack#L12"], mo_khoa: ["jack-gio"], bi_danh: ["tiệm sửa xe"]}},
  {ten: "Nhà Johny", props: {nguon_chunk: ["40_johny#L4", "40_johny#L5", "41_margaret#L1", "41_margaret#L16", "41_margaret#L20"], mo_khoa: ["margaret-dong-ho"], bi_danh: ["nhà của Johny"]}},
  {ten: "Ngăn kéo tủ đầu giường", props: {nguon_chunk: ["10_james#L4", "11_michael#L4"], mo_khoa: []}},
  {ten: "Tủ quần áo trong nhà cũ của Johny", props: {nguon_chunk: ["41_margaret#L6"], mo_khoa: ["margaret-gia-dinh"], bi_danh: ["tủ quần áo"]}},
  {ten: "Trường cấp 3", props: {nguon_chunk: ["21_brad#L2"], mo_khoa: []}},
  {ten: "Trường đại học", props: {nguon_chunk: ["21_brad#L2"], mo_khoa: []}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:DiaDiem
SET e += row.props;

UNWIND [
  {ten: "Giả thuyết giết người rồi tự sát", props: {nguon_chunk: ["10_james#L6", "10_james#L7", "10_james#L9", "11_michael#L9", "21_brad#L13", "30_tin-don-khu-pho#L5"], mo_khoa: [], trang_thai: "dang_mo"}},
  {ten: "Giả thuyết cặp đôi Chris–Danie bất hòa", props: {nguon_chunk: ["20_wills#L2", "21_brad#L6", "21_brad#L10", "30_tin-don-khu-pho#L3"], mo_khoa: [], trang_thai: "dang_mo"}},
  {ten: "Giả thuyết Chris mất kiểm soát", props: {nguon_chunk: ["21_brad#L4", "21_brad#L11", "30_tin-don-khu-pho#L4"], mo_khoa: [], trang_thai: "dang_mo"}},
  {ten: "Giả thuyết Chris tự bắn mình", props: {nguon_chunk: ["12_edward#L9", "12_edward#L10", "12_edward#L16"], mo_khoa: ["edward-tay-phai"], trang_thai: "dang_mo"}},
  {ten: "Giả thuyết có người thứ ba tại hiện trường", props: {nguon_chunk: ["11_michael#L5", "11_michael#L10", "12_edward#L15"], mo_khoa: [], trang_thai: "dang_mo"}},
  {ten: "Giả thuyết Danie tự sát hoặc chống cự", props: {nguon_chunk: ["12_edward#L3"], mo_khoa: [], trang_thai: "dang_mo"}},
  {ten: "Giả thuyết nạn nhân tự mở cửa sổ", props: {nguon_chunk: ["10_james#L8", "11_michael#L10"], mo_khoa: [], trang_thai: "dang_mo"}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:GiaThuyet
SET e += row.props;

UNWIND [
  {ten: "Chris", props: {nguon_chunk: ["10_james#L1", "10_james#L4", "10_james#L5", "11_michael#L1", "11_michael#L4", "11_michael#L8", "12_edward#L8", "12_edward#L11", "20_wills#L1", "20_wills#L2", "20_wills#L7", "20_wills#L8", "21_brad#L1", "21_brad#L2", "21_brad#L3", "21_brad#L4", "21_brad#L5", "21_brad#L6", "21_brad#L7", "21_brad#L9", "22_jack#L1", "22_jack#L7", "30_tin-don-khu-pho#L1", "30_tin-don-khu-pho#L3", "30_tin-don-khu-pho#L4", "31_thomas#L1", "32_daniel#L1"], mo_khoa: ["jack-gio"], gioi_tinh: "nam", vai_tro: ["nan_nhan"]}},
  {ten: "Danie", props: {nguon_chunk: ["10_james#L1", "11_michael#L1", "12_edward#L3", "12_edward#L5", "20_wills#L1", "20_wills#L2", "20_wills#L8", "21_brad#L1", "21_brad#L6", "21_brad#L7", "21_brad#L8", "21_brad#L9", "21_brad#L12", "22_jack#L1", "22_jack#L7", "30_tin-don-khu-pho#L1", "30_tin-don-khu-pho#L3", "30_tin-don-khu-pho#L4", "31_thomas#L1", "32_daniel#L1"], mo_khoa: ["jack-gio"], gioi_tinh: "nu", vai_tro: ["nan_nhan"]}},
  {ten: "James", props: {nguon_chunk: ["10_james#L5", "10_james#L6", "10_james#L7", "10_james#L8", "10_james#L9", "10_james#L10", "10_james#L11"], mo_khoa: [], gioi_tinh: "nam", vai_tro: ["chuyen_mon"], nghe_nghiep: "cảnh sát", bi_danh: ["Cảnh sát 1"]}},
  {ten: "Michael", props: {nguon_chunk: ["10_james#L10", "11_michael#L6", "11_michael#L7", "11_michael#L8", "11_michael#L9", "11_michael#L10", "11_michael#L11", "11_michael#L12", "11_michael#L13"], mo_khoa: [], gioi_tinh: "nam", vai_tro: ["chuyen_mon"], nghe_nghiep: "cảnh sát", bi_danh: ["Cảnh sát 2"]}},
  {ten: "Wills", props: {nguon_chunk: ["10_james#L2", "11_michael#L2", "20_wills#L1", "20_wills#L2", "20_wills#L3", "20_wills#L4", "20_wills#L5", "20_wills#L6", "20_wills#L7", "20_wills#L8", "20_wills#L9", "20_wills#L10", "20_wills#L11"], mo_khoa: [], gioi_tinh: "nam", vai_tro: ["nhan_chung"]}},
  {ten: "Daniel", props: {nguon_chunk: ["30_tin-don-khu-pho#L1", "30_tin-don-khu-pho#L6", "32_daniel#L1"], mo_khoa: [], gioi_tinh: "khong_ro", vai_tro: ["nhan_chung"], bi_danh: ["Người đi đường 1"]}},
  {ten: "Thomas", props: {nguon_chunk: ["30_tin-don-khu-pho#L1", "30_tin-don-khu-pho#L6", "31_thomas#L1", "31_thomas#L2", "31_thomas#L3"], mo_khoa: [], gioi_tinh: "khong_ro", vai_tro: ["nhan_chung"], bi_danh: ["Người đi đường 2"]}},
  {ten: "Brad", props: {nguon_chunk: ["21_brad#L2", "21_brad#L3", "21_brad#L4", "21_brad#L6", "21_brad#L7", "21_brad#L9", "21_brad#L10", "21_brad#L11", "21_brad#L12", "21_brad#L13", "21_brad#L14", "21_brad#L15"], mo_khoa: [], gioi_tinh: "khong_ro", vai_tro: ["nhan_chung"]}},
  {ten: "Jack", props: {nguon_chunk: ["22_jack#L1", "22_jack#L2", "22_jack#L3", "22_jack#L6", "22_jack#L7", "22_jack#L8", "22_jack#L9", "22_jack#L10", "22_jack#L11", "22_jack#L12", "22_jack#L13"], mo_khoa: ["jack-anh", "jack-gio"], gioi_tinh: "khong_ro", vai_tro: ["nhan_chung"], nghe_nghiep: "sửa xe"}},
  {ten: "Johny", props: {nguon_chunk: ["31_thomas#L3", "40_johny#L1", "40_johny#L2", "40_johny#L3", "40_johny#L4", "40_johny#L5", "40_johny#L6", "40_johny#L7", "40_johny#L8", "40_johny#L9", "40_johny#L10", "40_johny#L11", "40_johny#L12", "40_johny#L13", "40_johny#L14", "41_margaret#L1", "41_margaret#L2", "41_margaret#L6", "41_margaret#L7", "41_margaret#L8", "41_margaret#L9", "41_margaret#L10", "41_margaret#L11", "41_margaret#L12", "41_margaret#L13", "41_margaret#L15", "41_margaret#L17", "41_margaret#L19"], mo_khoa: ["johny-anh", "johny-mau-thuan-bong", "johny-mau-thuan-dong-ho", "johny-mau-thuan-hien-truong", "johny-mau-thuan-xe", "margaret-gia-dinh", "margaret-johny-gan-day", "margaret-toi-qua"], gioi_tinh: "nam", vai_tro: ["nhan_chung"]}},
  {ten: "Margaret", props: {nguon_chunk: ["40_johny#L5", "40_johny#L13", "41_margaret#L1", "41_margaret#L4", "41_margaret#L5", "41_margaret#L6", "41_margaret#L7", "41_margaret#L9", "41_margaret#L10", "41_margaret#L11", "41_margaret#L12", "41_margaret#L13", "41_margaret#L15", "41_margaret#L16", "41_margaret#L17", "41_margaret#L18", "41_margaret#L19", "41_margaret#L20"], mo_khoa: ["johny-mau-thuan-dong-ho", "margaret-dong-ho", "margaret-gia-dinh", "margaret-johny-gan-day", "margaret-toi-qua"], gioi_tinh: "nu", vai_tro: ["nguoi_than"], bi_danh: ["Bà Johny", "bà ngoại của Johny"]}},
  {ten: "Edward", props: {nguon_chunk: ["10_james#L11", "11_michael#L12", "12_edward#L1", "12_edward#L3", "12_edward#L4", "12_edward#L9", "12_edward#L10", "12_edward#L12", "12_edward#L14", "12_edward#L15", "12_edward#L16", "12_edward#L17", "12_edward#L18", "12_edward#L19"], mo_khoa: ["edward-tay-phai"], gioi_tinh: "khong_ro", vai_tro: ["chuyen_mon"], nghe_nghiep: "pháp y", bi_danh: ["Pháp y", "bác sĩ pháp y"]}},
  {ten: "Robert", props: {nguon_chunk: ["41_margaret#L2", "41_margaret#L3", "41_margaret#L4"], mo_khoa: ["margaret-gia-dinh", "margaret-tay-trai"], gioi_tinh: "nam", vai_tro: ["nguoi_than"], bi_danh: ["cha của Johny"]}},
  {ten: "Ellen", props: {nguon_chunk: ["41_margaret#L1", "41_margaret#L2", "41_margaret#L4", "41_margaret#L9", "41_margaret#L10", "41_margaret#L14"], mo_khoa: ["margaret-gia-dinh", "margaret-toi-qua"], gioi_tinh: "nu", vai_tro: ["nguoi_than"], bi_danh: ["mẹ của Johny"]}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:Nguoi
SET e += row.props;

UNWIND [
  {ten: "Nghe hàng xóm kể rằng Chris là một người chồng tồi tệ", props: {nguon_chunk: ["10_james#L5", "11_michael#L8"], mo_khoa: [], nguoi_khai: "James và Michael", do_tin_cay: "thap", loai: "nghe_ke"}},
  {ten: "Chris giết Danie rồi sau đó Chris tự sát", props: {nguon_chunk: ["10_james#L6"], mo_khoa: [], nguoi_khai: "James", do_tin_cay: "thap", loai: "ket_luan_chuyen_mon"}},
  {ten: "Dựa vào khẩu súng của Chris, dấu vân tay của Chris trên súng và lời hàng xóm về những lần cãi nhau để kết luận tự sát", props: {nguon_chunk: ["10_james#L7"], mo_khoa: [], nguoi_khai: "James", do_tin_cay: "thap", loai: "ket_luan_chuyen_mon"}},
  {ten: "Cửa sổ là do nạn nhân mở ra rồi quên khóa lại", props: {nguon_chunk: ["10_james#L8"], mo_khoa: [], nguoi_khai: "James", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "15 phút giữa hai tiếng súng là do Chris say rượu nên do dự rồi mới tự sát", props: {nguon_chunk: ["10_james#L9"], mo_khoa: [], nguoi_khai: "James", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Không để ý vết cạy trên chốt cửa sổ; Michael mới là người thấy vết đó", props: {nguon_chunk: ["10_james#L10"], mo_khoa: [], nguoi_khai: "James", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Chỉ biết dấu vân tay của Chris có trên khẩu súng và bảo người chơi hỏi Edward về các chi tiết pháp y", props: {nguon_chunk: ["10_james#L11"], mo_khoa: [], nguoi_khai: "James", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không tìm được dấu vết nào thêm vì mưa lớn đã xóa hết dấu chân dưới bệ cửa sổ", props: {nguon_chunk: ["11_michael#L6"], mo_khoa: [], nguoi_khai: "Michael", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Đêm qua trời mưa rất lớn", props: {nguon_chunk: ["11_michael#L7", "20_wills#L3"], mo_khoa: [], nguoi_khai: "Michael và Wills", do_tin_cay: "cao", loai: "quan_sat_truc_tiep"}},
  {ten: "Nghi ngờ nhưng không khẳng định Chris giết Danie rồi tự sát", props: {nguon_chunk: ["11_michael#L9"], mo_khoa: [], nguoi_khai: "Michael", do_tin_cay: "thap", loai: "ket_luan_chuyen_mon"}},
  {ten: "Cửa sổ có thể do kẻ đột nhập nhưng cũng có thể nạn nhân mở cho mát", props: {nguon_chunk: ["11_michael#L10"], mo_khoa: [], nguoi_khai: "Michael", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Thấy 15 phút giữa hai tiếng súng là bất thường nhưng chưa giải thích được", props: {nguon_chunk: ["11_michael#L11"], mo_khoa: [], nguoi_khai: "Michael", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Không biết chi tiết pháp y và bảo người chơi hỏi Edward", props: {nguon_chunk: ["11_michael#L12"], mo_khoa: [], nguoi_khai: "Michael", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không biết ai có thể là kẻ đột nhập", props: {nguon_chunk: ["11_michael#L13"], mo_khoa: [], nguoi_khai: "Michael", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Danie bị bắn ở khoảng cách dưới 10 cm", props: {nguon_chunk: ["12_edward#L1"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "cao", loai: "ket_luan_chuyen_mon"}},
  {ten: "Thấy trên tay Danie không có dấu ẩu đả và không có dấu hiệu cầm súng", props: {nguon_chunk: ["12_edward#L3"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "cao", loai: "ket_luan_chuyen_mon"}},
  {ten: "Không xác định được vết thương cũ trên tay Danie do người khác hay do chính Danie gây ra", props: {nguon_chunk: ["12_edward#L4"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "trung_binh", loai: "ket_luan_chuyen_mon"}},
  {ten: "Thấy dấu vân tay của Chris trên khẩu súng rõ và gọn bất thường, như thể súng được ấn vào tay Chris", props: {nguon_chunk: ["12_edward#L9"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "trung_binh", loai: "ket_luan_chuyen_mon"}},
  {ten: "Một người tự bắn bằng tay trái rất khó tạo ra vết đạn ở thái dương phải", props: {nguon_chunk: ["12_edward#L10"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "trung_binh", loai: "ket_luan_chuyen_mon"}},
  {ten: "Không tìm thấy dấu vân tay lạ nào ở hiện trường ngoài dấu vân tay của hai nạn nhân", props: {nguon_chunk: ["12_edward#L12"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "cao", loai: "ket_luan_chuyen_mon"}},
  {ten: "Không chắc Chris là người đã bắn Danie và cho rằng khó kết luận chính xác", props: {nguon_chunk: ["12_edward#L14"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "trung_binh", loai: "ket_luan_chuyen_mon"}},
  {ten: "Các dấu vết phù hợp với khả năng có người khác ở hiện trường nhưng không tự kết luận có người thứ ba", props: {nguon_chunk: ["12_edward#L15"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "trung_binh", loai: "ket_luan_chuyen_mon"}},
  {ten: "Nếu Chris thuận tay phải thì giả thuyết Chris tự sát càng khó đứng vững", props: {nguon_chunk: ["12_edward#L16"], mo_khoa: ["edward-tay-phai"], nguoi_khai: "Edward", do_tin_cay: "trung_binh", loai: "ket_luan_chuyen_mon"}},
  {ten: "Chỉ ước lượng thời điểm tử vong quanh 21:00 và lấy giờ cụ thể từ lời khai của hàng xóm", props: {nguon_chunk: ["12_edward#L17"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "trung_binh", loai: "ket_luan_chuyen_mon"}},
  {ten: "Chưa từng quen Chris khi Chris còn sống nên không biết Chris thuận tay nào", props: {nguon_chunk: ["12_edward#L18"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không biết ai đã để lại những vết mờ giống găng tay ở tay nắm cửa và bệ cửa sổ", props: {nguon_chunk: ["12_edward#L19"], mo_khoa: [], nguoi_khai: "Edward", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Nghe tiếng Chris và Danie to tiếng với nhau gần như mỗi tối", props: {nguon_chunk: ["20_wills#L2"], mo_khoa: [], nguoi_khai: "Wills", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Thấy lạ vì hai tiếng súng cách nhau tận 15 phút", props: {nguon_chunk: ["20_wills#L5"], mo_khoa: [], nguoi_khai: "Wills", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Chris là một người chồng tồi tệ", props: {nguon_chunk: ["20_wills#L7"], mo_khoa: [], nguoi_khai: "Wills", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Chưa từng thấy Chris đánh Danie, chỉ nghe tiếng cãi nhau", props: {nguon_chunk: ["20_wills#L8"], mo_khoa: [], nguoi_khai: "Wills", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Chỉ nghe tiếng cãi nhau qua tường và không nghe rõ từng chữ", props: {nguon_chunk: ["20_wills#L9"], mo_khoa: [], nguoi_khai: "Wills", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Không biết ai đã nổ súng và không biết có ai ra vào nhà Chris vì mưa to nên không nhìn ra ngoài", props: {nguon_chunk: ["20_wills#L10"], mo_khoa: [], nguoi_khai: "Wills", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không biết gì về kết quả pháp y, chiếc cửa sổ hay khẩu súng", props: {nguon_chunk: ["20_wills#L11"], mo_khoa: [], nguoi_khai: "Wills", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Chris là người có tham vọng và lạc quan", props: {nguon_chunk: ["21_brad#L3"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Chris không dễ bị mất kiểm soát", props: {nguon_chunk: ["21_brad#L4"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Nghe Chris kể rằng Chris và Danie đang lên kế hoạch đi du lịch cùng nhau", props: {nguon_chunk: ["21_brad#L6"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "trung_binh", loai: "nghe_ke"}},
  {ten: "Nghe Chris kể rằng những lúc Danie say thì hai người hay to tiếng với nhau", props: {nguon_chunk: ["21_brad#L7"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "trung_binh", loai: "nghe_ke"}},
  {ten: "Nghe Chris kể rằng Chris luôn ở bên chăm sóc Danie", props: {nguon_chunk: ["21_brad#L9"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "trung_binh", loai: "nghe_ke"}},
  {ten: "Chris và Danie yêu nhau sâu đậm", props: {nguon_chunk: ["21_brad#L10"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "trung_binh", loai: "nghe_ke"}},
  {ten: "Không tin Chris từng đánh Danie và cho rằng đó là lời đồn của hàng xóm", props: {nguon_chunk: ["21_brad#L11"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Chỉ gặp Danie thông qua Chris nên biết rất ít về Danie khi không có Chris", props: {nguon_chunk: ["21_brad#L12"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không tin Chris giết Danie rồi tự sát", props: {nguon_chunk: ["21_brad#L13"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Không biết chi tiết hiện trường, pháp y, cửa sổ hay giờ của hai tiếng súng", props: {nguon_chunk: ["21_brad#L14"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không biết Chris có giữ súng hay không", props: {nguon_chunk: ["21_brad#L15"], mo_khoa: [], nguoi_khai: "Brad", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Thấy Chris và Danie đã uống khá nhiều rượu nhưng không cãi nhau", props: {nguon_chunk: ["22_jack#L7"], mo_khoa: ["jack-gio"], nguoi_khai: "Jack", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Không nhìn thấy ai chụp tấm ảnh chiếc xe của mình vì trời mưa và tối", props: {nguon_chunk: ["22_jack#L8"], mo_khoa: ["jack-gio"], nguoi_khai: "Jack", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Mình chỉ ghé xem xe và không liên quan gì đến vụ án", props: {nguon_chunk: ["22_jack#L9"], mo_khoa: ["jack-anh"], nguoi_khai: "Jack", do_tin_cay: "cao", loai: "quan_sat_truc_tiep"}},
  {ten: "Sợ bị nghi ngờ vì có thể là người ngoài cuối cùng đã gặp Chris và Danie khi họ còn sống", props: {nguon_chunk: ["22_jack#L10"], mo_khoa: ["jack-anh"], nguoi_khai: "Jack", do_tin_cay: "trung_binh", loai: "suy_doan"}},
  {ten: "Không biết ai đã chụp tấm ảnh chiếc xe của mình trước nhà Chris", props: {nguon_chunk: ["22_jack#L11"], mo_khoa: ["jack-anh"], nguoi_khai: "Jack", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Đã về tiệm sau 20:50 nên không biết chuyện xảy ra sau đó và không nghe tiếng súng", props: {nguon_chunk: ["22_jack#L12"], mo_khoa: ["jack-gio"], nguoi_khai: "Jack", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không biết chi tiết hiện trường hay kết quả pháp y", props: {nguon_chunk: ["22_jack#L13"], mo_khoa: [], nguoi_khai: "Jack", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Tối qua có hai tiếng súng nhưng không rõ giờ", props: {nguon_chunk: ["30_tin-don-khu-pho#L2"], mo_khoa: [], nguoi_khai: "Người dân khu phố", do_tin_cay: "thap", loai: "tin_don"}},
  {ten: "Chris và Danie khóa mình trong nhà vì hay cãi nhau", props: {nguon_chunk: ["30_tin-don-khu-pho#L3"], mo_khoa: [], nguoi_khai: "Người dân khu phố", do_tin_cay: "thap", loai: "tin_don"}},
  {ten: "Chris từng đánh Danie", props: {nguon_chunk: ["30_tin-don-khu-pho#L4"], mo_khoa: [], nguoi_khai: "Người dân khu phố", do_tin_cay: "thap", loai: "tin_don"}},
  {ten: "Chris đã giết Danie rồi tự sát", props: {nguon_chunk: ["30_tin-don-khu-pho#L5"], mo_khoa: [], nguoi_khai: "Người dân khu phố", do_tin_cay: "thap", loai: "tin_don"}},
  {ten: "Không biết chi tiết hiện trường, kết quả pháp y, chiếc cửa sổ hay khẩu súng", props: {nguon_chunk: ["30_tin-don-khu-pho#L6"], mo_khoa: [], nguoi_khai: "Thomas và Daniel", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Kể lại tin đồn Chris từng đánh Danie như một chuyện chắc chắn", props: {nguon_chunk: ["31_thomas#L1"], mo_khoa: [], nguoi_khai: "Thomas", do_tin_cay: "thap", loai: "tin_don"}},
  {ten: "Người trong khu ai cũng nói Chris đánh Danie nhưng không nêu được ai tận mắt thấy", props: {nguon_chunk: ["31_thomas#L2"], mo_khoa: [], nguoi_khai: "Thomas", do_tin_cay: "thap", loai: "tin_don"}},
  {ten: "Biết Johny là cậu thanh niên hay đi chụp ảnh trong khu phố", props: {nguon_chunk: ["31_thomas#L3"], mo_khoa: [], nguoi_khai: "Thomas", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Nghe nói Chris từng đánh Danie và kể lại như một lời đồn chứ không khẳng định", props: {nguon_chunk: ["32_daniel#L1"], mo_khoa: [], nguoi_khai: "Daniel", do_tin_cay: "thap", loai: "tin_don"}},
  {ten: "Nhận ra người chơi là thám tử vì đã thấy người chơi ở hiện trường", props: {nguon_chunk: ["40_johny#L1"], mo_khoa: [], nguoi_khai: "Johny", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Làm rơi mấy tấm ảnh, lúng túng và cảm ơn người chơi đã nhặt giúp", props: {nguon_chunk: ["40_johny#L2"], mo_khoa: [], nguoi_khai: "Johny", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Mình tình cờ chụp trúng nhà Chris và không để ý đến chiếc xe trong ảnh", props: {nguon_chunk: ["40_johny#L3"], mo_khoa: ["johny-anh"], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Tối qua mình ở nhà xem bóng", props: {nguon_chunk: ["40_johny#L4"], mo_khoa: [], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Giữ lời khai rằng lúc 21:00 mình đang ở nhà xem bóng", props: {nguon_chunk: ["40_johny#L6"], mo_khoa: [], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Né tránh câu hỏi về cha mẹ và nói bà đã kể rồi thì thôi", props: {nguon_chunk: ["40_johny#L8"], mo_khoa: [], nguoi_khai: "Johny", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Mình chụp phong cảnh mưa vì khu nhà Chris đẹp", props: {nguon_chunk: ["40_johny#L9"], mo_khoa: ["johny-anh"], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Vẫn giữ lời khai ban đầu rằng mình ở nhà xem bóng khi vụ án xảy ra", props: {nguon_chunk: ["40_johny#L10"], mo_khoa: [], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Lúng túng khi bị chỉ ra trận bóng đã hết lúc 20:30 mà ảnh 20:58 vẫn chiếu bóng, và nói chắc là xem lại hoặc đồng hồ hỏng", props: {nguon_chunk: ["40_johny#L11"], mo_khoa: ["johny-mau-thuan-bong"], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Lúng túng khi bị chỉ ra xe của Jack chỉ đậu trước nhà Chris từ 20:40 đến 20:50, và nói mình chụp ảnh đó từ hôm khác", props: {nguon_chunk: ["40_johny#L12"], mo_khoa: ["johny-mau-thuan-xe"], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Im lặng và đổi chủ đề khi bị nói rằng bà Margaret thấy đồng hồ phòng khách chạy nhanh 30 phút", props: {nguon_chunk: ["40_johny#L13"], mo_khoa: ["johny-mau-thuan-dong-ho"], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "Mất bình tĩnh khi bị nói hiện trường giống hệt chuyện của cha mẹ mình: 15 phút giữa hai phát súng, bắn vào bụng và súng ở tay trái", props: {nguon_chunk: ["40_johny#L14"], mo_khoa: ["johny-mau-thuan-hien-truong"], nguoi_khai: "Johny", do_tin_cay: "thap", loai: "quan_sat_truc_tiep"}},
  {ten: "12 năm trước Robert bắn Ellen vào bụng ở cự ly gần rồi khoảng 15 phút sau tự bắn vào đầu", props: {nguon_chunk: ["41_margaret#L4"], mo_khoa: ["margaret-gia-dinh"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Cảnh sát năm đó kết luận Robert giết vợ rồi tự sát và đóng hồ sơ rất nhanh", props: {nguon_chunk: ["41_margaret#L5"], mo_khoa: ["margaret-gia-dinh"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Nghe kể rằng Johny trốn trong tủ quần áo, nghe cả hai tiếng súng và đếm từng phút ở giữa", props: {nguon_chunk: ["41_margaret#L6"], mo_khoa: ["margaret-gia-dinh"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "nghe_ke"}},
  {ten: "Nghe kể rằng chính Johny tìm thấy xác cha mẹ vào sáng hôm sau", props: {nguon_chunk: ["41_margaret#L7"], mo_khoa: ["margaret-gia-dinh"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "nghe_ke"}},
  {ten: "Johny từng nói với Margaret rằng trong 15 phút đó, nếu có ai làm gì thì mẹ đã không chết", props: {nguon_chunk: ["41_margaret#L9"], mo_khoa: ["margaret-gia-dinh"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Johny từng nói với Margaret rằng mẹ cũng có lỗi vì cứ ở lại bao che cho ông ta", props: {nguon_chunk: ["41_margaret#L10"], mo_khoa: ["margaret-gia-dinh"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Vài tháng nay Johny hay ra ngoài buổi tối, về nhà ướt mưa và thức khuya rửa ảnh trong phòng", props: {nguon_chunk: ["41_margaret#L11"], mo_khoa: ["margaret-johny-gan-day"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Johny nhắc nhiều đến một cái nhà có tiếng cãi nhau gần đây và nói nó giống hệt nhà mình ngày xưa", props: {nguon_chunk: ["41_margaret#L12"], mo_khoa: ["margaret-johny-gan-day"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Johny từng nói với Margaret rằng những nhà như thế rồi cũng kết thúc như bố mẹ cháu, không ai làm gì cả", props: {nguon_chunk: ["41_margaret#L13"], mo_khoa: ["margaret-johny-gan-day"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Uống thuốc ngủ và đi ngủ trước 20:30 nên không biết Johny có ở nhà lúc 21:00 hay không", props: {nguon_chunk: ["41_margaret#L15"], mo_khoa: ["margaret-toi-qua"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Thấy đồng hồ phòng khách chạy nhanh khoảng 30 phút, đã chỉnh lại, và Johny nói chắc là hết pin", props: {nguon_chunk: ["41_margaret#L16"], mo_khoa: ["margaret-dong-ho"], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}},
  {ten: "Tin Johny là đứa cháu ngoan chỉ bị tổn thương vì chuyện cũ", props: {nguon_chunk: ["41_margaret#L17"], mo_khoa: [], nguoi_khai: "Margaret", do_tin_cay: "thap", loai: "suy_doan"}},
  {ten: "Chỉ nghe nói có một vụ án mạng trong khu phố và không biết chi tiết pháp y hay hiện trường", props: {nguon_chunk: ["41_margaret#L18"], mo_khoa: [], nguoi_khai: "Margaret", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Không biết cái nhà có tiếng cãi nhau mà Johny nhắc là nhà nào cụ thể", props: {nguon_chunk: ["41_margaret#L19"], mo_khoa: ["margaret-johny-gan-day"], nguoi_khai: "Margaret", do_tin_cay: "cao", loai: "gioi_han_hieu_biet"}},
  {ten: "Thấy đôi găng tay trên bàn của Johny nhưng không để ý nó dùng để làm gì", props: {nguon_chunk: ["41_margaret#L20"], mo_khoa: [], nguoi_khai: "Margaret", do_tin_cay: "trung_binh", loai: "quan_sat_truc_tiep"}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:NhanDinh
SET e += row.props;

UNWIND [
  {ten: "Cặp đôi Chris–Danie", props: {nguon_chunk: ["10_james#L1", "11_michael#L1", "20_wills#L1", "21_brad#L1", "22_jack#L1", "30_tin-don-khu-pho#L1", "30_tin-don-khu-pho#L3"], mo_khoa: [], bi_danh: ["cặp đôi", "Chris và Danie", "vợ chồng Chris và Danie"]}},
  {ten: "Người dân khu phố", props: {nguon_chunk: ["20_wills#L1", "30_tin-don-khu-pho#L1", "30_tin-don-khu-pho#L2", "30_tin-don-khu-pho#L3", "30_tin-don-khu-pho#L4", "30_tin-don-khu-pho#L5"], mo_khoa: [], bi_danh: ["hàng xóm", "người dân"]}},
  {ten: "Gia đình Johny", props: {nguon_chunk: ["40_johny#L5", "41_margaret#L1", "41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"], bi_danh: ["gia đình của Johny"]}},
  {ten: "Ba mẹ Johny", props: {nguon_chunk: ["40_johny#L8", "40_johny#L14", "41_margaret#L2", "41_margaret#L7", "41_margaret#L13"], mo_khoa: ["johny-mau-thuan-hien-truong", "margaret-gia-dinh", "margaret-johny-gan-day"], bi_danh: ["cha mẹ của Johny", "cha mẹ Johny"]}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:Nhom
SET e += row.props;

UNWIND [
  {ten: "Vụ án mạng đêm qua", props: {nguon_chunk: ["00_boi-canh-chung#L1", "10_james#L1", "11_michael#L1", "20_wills#L10", "41_margaret#L18"], mo_khoa: [], bi_danh: ["vụ án", "án mạng", "vụ giết người"]}},
  {ten: "Tiếng súng thứ nhất", props: {nguon_chunk: ["10_james#L2", "10_james#L9", "11_michael#L2", "11_michael#L11", "20_wills#L4", "20_wills#L5", "30_tin-don-khu-pho#L2"], mo_khoa: []}},
  {ten: "Tiếng súng thứ hai", props: {nguon_chunk: ["10_james#L2", "10_james#L9", "11_michael#L2", "11_michael#L11", "20_wills#L4", "20_wills#L5", "20_wills#L6", "30_tin-don-khu-pho#L2"], mo_khoa: []}},
  {ten: "Danie bị bắn", props: {nguon_chunk: ["10_james#L3", "11_michael#L3", "12_edward#L1", "12_edward#L2"], mo_khoa: []}},
  {ten: "Chris bị bắn vào đầu", props: {nguon_chunk: ["10_james#L3", "11_michael#L3", "12_edward#L6", "12_edward#L7"], mo_khoa: []}},
  {ten: "Cuộc gọi cảnh sát của Wills", props: {nguon_chunk: ["20_wills#L6"], mo_khoa: []}},
  {ten: "Cãi nhau giữa Chris và Danie", props: {nguon_chunk: ["10_james#L7", "20_wills#L2", "20_wills#L9", "21_brad#L7"], mo_khoa: [], bi_danh: ["tiếng cãi nhau", "tiếng to tiếng"]}},
  {ten: "Chuyến ghé nhà Chris của Jack", props: {nguon_chunk: ["22_jack#L3", "22_jack#L4"], mo_khoa: ["jack-anh", "jack-gio"]}},
  {ten: "Vụ án của ba mẹ Johny", props: {nguon_chunk: ["40_johny#L14", "41_margaret#L4", "41_margaret#L5", "41_margaret#L6", "41_margaret#L8"], mo_khoa: ["johny-mau-thuan-hien-truong", "margaret-gia-dinh"], bi_danh: ["vụ án năm xưa", "chuyện năm xưa"]}},
  {ten: "Ngày giỗ của Ellen", props: {nguon_chunk: ["41_margaret#L14"], mo_khoa: ["margaret-toi-qua"]}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:SuKien
SET e += row.props;

UNWIND [
  {ten: "Mười hai năm trước", props: {nguon_chunk: ["41_margaret#L4"], mo_khoa: ["margaret-gia-dinh"], thu_tu: "1", bi_danh: ["12 năm trước"]}},
  {ten: "Vài tháng trước đêm án mạng", props: {nguon_chunk: ["41_margaret#L11", "41_margaret#L12"], mo_khoa: ["margaret-johny-gan-day"], thu_tu: "2", bi_danh: ["vài tháng nay", "gần đây"]}},
  {ten: "Đêm xảy ra án mạng", props: {nguon_chunk: ["00_boi-canh-chung#L1", "11_michael#L7", "20_wills#L3", "20_wills#L4", "22_jack#L3", "22_jack#L4", "40_johny#L4", "41_margaret#L14", "41_margaret#L15"], mo_khoa: ["jack-anh", "jack-gio", "margaret-toi-qua"], thu_tu: "3", bi_danh: ["tối qua", "đêm qua"]}},
  {ten: "Trước 20:30 đêm án mạng", props: {nguon_chunk: ["41_margaret#L15"], mo_khoa: ["margaret-toi-qua"], thu_tu: "4", bi_danh: ["trước 20:30"]}},
  {ten: "Khoảng 20:40–20:50", props: {nguon_chunk: ["22_jack#L4", "22_jack#L5", "22_jack#L8", "40_johny#L12"], mo_khoa: ["jack-gio", "johny-mau-thuan-xe"], thu_tu: "5", bi_danh: ["20:40", "20:50"]}},
  {ten: "Lúc 21:00", props: {nguon_chunk: ["10_james#L2", "10_james#L3", "11_michael#L2", "11_michael#L3", "12_edward#L17", "20_wills#L4", "40_johny#L6", "40_johny#L10", "41_margaret#L15"], mo_khoa: ["margaret-toi-qua"], thu_tu: "6", bi_danh: ["21:00", "21h", "9 giờ tối"]}},
  {ten: "Lúc 21:15", props: {nguon_chunk: ["10_james#L2", "10_james#L3", "11_michael#L2", "11_michael#L3", "20_wills#L4"], mo_khoa: [], thu_tu: "7", bi_danh: ["21:15", "9 giờ 15"]}},
  {ten: "Sáng hôm sau", props: {nguon_chunk: ["41_margaret#L16"], mo_khoa: ["margaret-dong-ho"], thu_tu: "8", bi_danh: ["sáng nay"]}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:ThoiGian
SET e += row.props;

UNWIND [
  {ten: "Khẩu súng", props: {nguon_chunk: ["10_james#L4", "10_james#L7", "10_james#L11", "11_michael#L4", "12_edward#L3", "12_edward#L8", "12_edward#L9", "21_brad#L15"], mo_khoa: [], trong_so_tay: "False", bi_danh: ["khẩu súng của Chris", "súng"]}},
  {ten: "Thi thể Chris", props: {nguon_chunk: ["12_edward#L6", "12_edward#L7", "12_edward#L8"], mo_khoa: [], trong_so_tay: "True"}},
  {ten: "Thi thể Danie", props: {nguon_chunk: ["12_edward#L1", "12_edward#L2", "12_edward#L3", "12_edward#L4"], mo_khoa: [], trong_so_tay: "True"}},
  {ten: "Cửa sổ", props: {nguon_chunk: ["10_james#L8", "11_michael#L5", "11_michael#L10", "12_edward#L13"], mo_khoa: [], trong_so_tay: "True", bi_danh: ["chiếc cửa sổ mở"]}},
  {ten: "Chốt cửa sổ", props: {nguon_chunk: ["10_james#L10", "11_michael#L5"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Bệ cửa sổ", props: {nguon_chunk: ["11_michael#L6", "12_edward#L13", "12_edward#L19"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Tay nắm cửa", props: {nguon_chunk: ["12_edward#L13", "12_edward#L19"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Vết cháy và tóc cháy trên thi thể Danie", props: {nguon_chunk: ["12_edward#L1"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Vết đạn xuyên bụng Danie", props: {nguon_chunk: ["12_edward#L2"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Vết thương cũ trên tay Danie", props: {nguon_chunk: ["12_edward#L4"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Lưỡi dao", props: {nguon_chunk: ["12_edward#L4"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Vết đạn ở thái dương phải của Chris", props: {nguon_chunk: ["12_edward#L6"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Vết thoát đạn bên trái đầu Chris", props: {nguon_chunk: ["12_edward#L7"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Dấu vết cầm súng trên tay trái Chris", props: {nguon_chunk: ["12_edward#L8"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Dấu vân tay của Chris trên khẩu súng", props: {nguon_chunk: ["10_james#L7", "12_edward#L9"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Xe của Jack", props: {nguon_chunk: ["22_jack#L4", "22_jack#L5", "22_jack#L6", "22_jack#L8"], mo_khoa: ["jack-gio"], trong_so_tay: "False", bi_danh: ["chiếc xe màu đỏ của Jack", "xe màu đỏ"]}},
  {ten: "Xe của cặp đôi Chris–Danie", props: {nguon_chunk: ["22_jack#L1"], mo_khoa: [], trong_so_tay: "False"}},
  {ten: "Tấm ảnh chiếc xe", props: {nguon_chunk: ["22_jack#L8", "22_jack#L11", "40_johny#L2", "40_johny#L3", "40_johny#L12"], mo_khoa: ["jack-anh", "jack-gio", "johny-anh", "johny-mau-thuan-xe"], trong_so_tay: "True", bi_danh: ["tấm hình chiếc xe", "tấm ảnh chiếc xe trước nhà Chris"]}},
  {ten: "Máy ảnh của Johny", props: {nguon_chunk: ["40_johny#L3", "41_margaret#L8"], mo_khoa: ["johny-anh", "margaret-gia-dinh"], trong_so_tay: "False", bi_danh: ["máy ảnh"]}},
  {ten: "Tấm ảnh có đồng hồ của Johny", props: {nguon_chunk: ["40_johny#L7", "40_johny#L11"], mo_khoa: ["johny-mau-thuan-bong"], trong_so_tay: "True", bi_danh: ["tấm ảnh ngoại phạm", "tấm ảnh bằng chứng"]}},
  {ten: "Chiếc đồng hồ trong tấm ảnh của Johny", props: {nguon_chunk: ["40_johny#L7", "40_johny#L11"], mo_khoa: ["johny-mau-thuan-bong"], trong_so_tay: "False"}},
  {ten: "Chiếc đồng hồ phòng khách nhà Johny", props: {nguon_chunk: ["40_johny#L13", "41_margaret#L16"], mo_khoa: ["johny-mau-thuan-dong-ho", "margaret-dong-ho"], trong_so_tay: "False", bi_danh: ["đồng hồ phòng khách"]}},
  {ten: "Bài báo cũ về vụ án năm xưa", props: {nguon_chunk: ["41_margaret#L8"], mo_khoa: ["margaret-gia-dinh"], trong_so_tay: "False", bi_danh: ["bài báo cũ"]}},
  {ten: "Đôi găng tay trên bàn của Johny", props: {nguon_chunk: ["41_margaret#L20"], mo_khoa: [], trong_so_tay: "False", bi_danh: ["đôi găng tay"]}}
] AS row
MERGE (e:ThucThe {ten: row.ten})
SET e:VatChung
SET e += row.props;

// ---------- 238 canh (loai doi xung khai MOT chieu, duoi day phat ca hai) ----------

UNWIND [
  {tu: "Chris", den: "Danie", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Robert", den: "Ellen", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:BAO_LUC_VOI]->(b)
SET r += row.props;

UNWIND [
  {tu: "Wills", den: "Tiếng súng thứ nhất", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L2", "11_michael#L2", "20_wills#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Tiếng súng thứ hai", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L2", "11_michael#L2", "20_wills#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Cãi nhau giữa Chris và Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Vụ án mạng đêm qua", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L10"], mo_khoa: [], phu_dinh: true}},
  {tu: "Johny", den: "Vụ án của ba mẹ Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L6"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Margaret", den: "Vụ án mạng đêm qua", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L18"], mo_khoa: [], phu_dinh: true}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CHUNG_KIEN]->(b)
SET r += row.props;

UNWIND [
  {tu: "Johny", den: "Đêm xảy ra án mạng", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Lúc 21:00", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L6", "40_johny#L10"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CO_CHUNG_CU_NGOAI_PHAM]->(b)
SET r += row.props;

UNWIND [
  {tu: "Danie", den: "Nồng độ cồn cao", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Nồng độ cồn cao", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L11"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Say đến gần như bất tỉnh", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L11"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Tham vọng", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Lạc quan", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Không dễ mất kiểm soát", props: {trang_thai: "suy_doan", nguon_chunk: ["21_brad#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Thuận tay phải", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Quá khứ khó khăn", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Từng tự làm đau mình trước khi gặp Chris", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Kỳ dị", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Kỳ dị", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Thích chụp ảnh", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L3", "41_margaret#L8"], mo_khoa: ["johny-anh", "margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Robert", den: "Nghiện rượu", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Robert", den: "Thuận tay trái", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L3"], mo_khoa: ["margaret-tay-trai"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CO_DAC_DIEM]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chốt cửa sổ", den: "Vết như bị cạy từ bên ngoài", props: {trang_thai: "xac_nhan", nguon_chunk: ["11_michael#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thi thể Danie", den: "Vết cháy và tóc cháy trên thi thể Danie", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thi thể Danie", den: "Vết đạn xuyên bụng Danie", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thi thể Danie", den: "Dấu ẩu đả", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L3"], mo_khoa: [], phu_dinh: true}},
  {tu: "Thi thể Danie", den: "Vết thương cũ trên tay Danie", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thi thể Chris", den: "Vết đạn ở thái dương phải của Chris", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thi thể Chris", den: "Vết thoát đạn bên trái đầu Chris", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thi thể Chris", den: "Dấu vết cầm súng trên tay trái Chris", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "Khẩu súng", den: "Dấu vân tay của Chris trên khẩu súng", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Dấu vân tay của Chris trên khẩu súng", den: "Rõ và gọn bất thường", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Tay nắm cửa", den: "Vết mờ giống vết găng tay", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L13"], mo_khoa: [], phu_dinh: false}},
  {tu: "Bệ cửa sổ", den: "Vết mờ giống vết găng tay", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L13"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chiếc đồng hồ phòng khách nhà Johny", den: "Chạy nhanh khoảng 30 phút", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L16"], mo_khoa: ["margaret-dong-ho"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CO_DAU_HIEU]->(b)
SET r += row.props;

UNWIND [
  {tu: "Danie", den: "Khẩu súng", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L3"], mo_khoa: [], phu_dinh: true}},
  {tu: "Chris", den: "Khẩu súng", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L8"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CO_DAU_VET_CAM]->(b)
SET r += row.props;

UNWIND [
  {tu: "Khẩu súng", den: "Ngăn kéo tủ đầu giường", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L4", "11_michael#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Tay nắm cửa", den: "Ngôi nhà nạn nhân", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L13"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Trường cấp 3", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Trường cấp 3", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Trường đại học", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Trường đại học", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Xe của Jack", den: "Ngôi nhà nạn nhân", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L4"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Jack", den: "Tiệm sửa xe của Jack", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L12"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Johny", den: "Nhà Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Tủ quần áo trong nhà cũ của Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L6"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Chiếc đồng hồ phòng khách nhà Johny", den: "Nhà Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L16"], mo_khoa: ["margaret-dong-ho"], phu_dinh: false}},
  {tu: "Đôi găng tay trên bàn của Johny", den: "Nhà Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L20"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CO_MAT_TAI]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chris", den: "Danie", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L1", "11_michael#L1", "20_wills#L1", "21_brad#L1", "30_tin-don-khu-pho#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Chris", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L1", "11_michael#L1", "20_wills#L1", "21_brad#L1", "30_tin-don-khu-pho#L1"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CO_QUAN_HE_TINH_CAM]->(b)
SET r += row.props;

UNWIND [
  {tu: "Người dân khu phố", den: "Cặp đôi Chris–Danie", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L3"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:CO_THAI_DO_VOI]->(b)
SET r += row.props;

UNWIND [
  {tu: "Vài tháng trước đêm án mạng", den: "Vài tháng nay Johny hay ra ngoài buổi tối, về nhà ướt mưa và thức khuya rửa ảnh trong phòng", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L11"], mo_khoa: ["margaret-johny-gan-day"], phu_dinh: false}},
  {tu: "Vài tháng trước đêm án mạng", den: "Johny nhắc nhiều đến một cái nhà có tiếng cãi nhau gần đây và nói nó giống hệt nhà mình ngày xưa", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L12"], mo_khoa: ["margaret-johny-gan-day"], phu_dinh: false}},
  {tu: "Trước 20:30 đêm án mạng", den: "Uống thuốc ngủ và đi ngủ trước 20:30 nên không biết Johny có ở nhà lúc 21:00 hay không", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L15"], mo_khoa: ["margaret-toi-qua"], phu_dinh: false}},
  {tu: "Sáng hôm sau", den: "Thấy đồng hồ phòng khách chạy nhanh khoảng 30 phút, đã chỉnh lại, và Johny nói chắc là hết pin", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L16"], mo_khoa: ["margaret-dong-ho"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:DANH_DAU]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chris", den: "Cãi nhau giữa Chris và Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L2", "21_brad#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Cãi nhau giữa Chris và Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L2", "21_brad#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Cuộc gọi cảnh sát của Wills", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Jack", den: "Chuyến ghé nhà Chris của Jack", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L3"], mo_khoa: ["jack-anh"], phu_dinh: false}},
  {tu: "Robert", den: "Vụ án của ba mẹ Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L4"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:GAY_RA]->(b)
SET r += row.props;

UNWIND [
  {tu: "Vết thương cũ trên tay Danie", den: "Lưỡi dao", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L4"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:GAY_RA_BOI]->(b)
SET r += row.props;

UNWIND [
  {tu: "Tấm ảnh chiếc xe", den: "Xe của Jack", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L8"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Tấm ảnh chiếc xe", den: "Ngôi nhà nạn nhân", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L3"], mo_khoa: ["johny-anh"], phu_dinh: false}},
  {tu: "Bài báo cũ về vụ án năm xưa", den: "Vụ án của ba mẹ Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L8"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:GHI_LAI]->(b)
SET r += row.props;

UNWIND [
  {tu: "James", den: "Nghe hàng xóm kể rằng Chris là một người chồng tồi tệ", props: {trang_thai: "tin_don", nguon_chunk: ["10_james#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "James", den: "Chris giết Danie rồi sau đó Chris tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "James", den: "Dựa vào khẩu súng của Chris, dấu vân tay của Chris trên súng và lời hàng xóm về những lần cãi nhau để kết luận tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "James", den: "Cửa sổ là do nạn nhân mở ra rồi quên khóa lại", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "James", den: "15 phút giữa hai tiếng súng là do Chris say rượu nên do dự rồi mới tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "James", den: "Không để ý vết cạy trên chốt cửa sổ; Michael mới là người thấy vết đó", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "James", den: "Chỉ biết dấu vân tay của Chris có trên khẩu súng và bảo người chơi hỏi Edward về các chi tiết pháp y", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L11"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Không tìm được dấu vết nào thêm vì mưa lớn đã xóa hết dấu chân dưới bệ cửa sổ", props: {trang_thai: "loi_khai", nguon_chunk: ["11_michael#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Đêm qua trời mưa rất lớn", props: {trang_thai: "loi_khai", nguon_chunk: ["11_michael#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Nghe hàng xóm kể rằng Chris là một người chồng tồi tệ", props: {trang_thai: "tin_don", nguon_chunk: ["11_michael#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Nghi ngờ nhưng không khẳng định Chris giết Danie rồi tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["11_michael#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Cửa sổ có thể do kẻ đột nhập nhưng cũng có thể nạn nhân mở cho mát", props: {trang_thai: "suy_doan", nguon_chunk: ["11_michael#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Thấy 15 phút giữa hai tiếng súng là bất thường nhưng chưa giải thích được", props: {trang_thai: "suy_doan", nguon_chunk: ["11_michael#L11"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Không biết chi tiết pháp y và bảo người chơi hỏi Edward", props: {trang_thai: "loi_khai", nguon_chunk: ["11_michael#L12"], mo_khoa: [], phu_dinh: false}},
  {tu: "Michael", den: "Không biết ai có thể là kẻ đột nhập", props: {trang_thai: "loi_khai", nguon_chunk: ["11_michael#L13"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Danie bị bắn ở khoảng cách dưới 10 cm", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Thấy trên tay Danie không có dấu ẩu đả và không có dấu hiệu cầm súng", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Không xác định được vết thương cũ trên tay Danie do người khác hay do chính Danie gây ra", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Thấy dấu vân tay của Chris trên khẩu súng rõ và gọn bất thường, như thể súng được ấn vào tay Chris", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Một người tự bắn bằng tay trái rất khó tạo ra vết đạn ở thái dương phải", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Không tìm thấy dấu vân tay lạ nào ở hiện trường ngoài dấu vân tay của hai nạn nhân", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L12"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Không chắc Chris là người đã bắn Danie và cho rằng khó kết luận chính xác", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L14"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Các dấu vết phù hợp với khả năng có người khác ở hiện trường nhưng không tự kết luận có người thứ ba", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L15"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Nếu Chris thuận tay phải thì giả thuyết Chris tự sát càng khó đứng vững", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L16"], mo_khoa: ["edward-tay-phai"], phu_dinh: false}},
  {tu: "Edward", den: "Chỉ ước lượng thời điểm tử vong quanh 21:00 và lấy giờ cụ thể từ lời khai của hàng xóm", props: {trang_thai: "loi_khai", nguon_chunk: ["12_edward#L17"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Chưa từng quen Chris khi Chris còn sống nên không biết Chris thuận tay nào", props: {trang_thai: "loi_khai", nguon_chunk: ["12_edward#L18"], mo_khoa: [], phu_dinh: false}},
  {tu: "Edward", den: "Không biết ai đã để lại những vết mờ giống găng tay ở tay nắm cửa và bệ cửa sổ", props: {trang_thai: "loi_khai", nguon_chunk: ["12_edward#L19"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Nghe tiếng Chris và Danie to tiếng với nhau gần như mỗi tối", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Đêm qua trời mưa rất lớn", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Thấy lạ vì hai tiếng súng cách nhau tận 15 phút", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Chris là một người chồng tồi tệ", props: {trang_thai: "suy_doan", nguon_chunk: ["20_wills#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Chưa từng thấy Chris đánh Danie, chỉ nghe tiếng cãi nhau", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Chỉ nghe tiếng cãi nhau qua tường và không nghe rõ từng chữ", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Không biết ai đã nổ súng và không biết có ai ra vào nhà Chris vì mưa to nên không nhìn ra ngoài", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Không biết gì về kết quả pháp y, chiếc cửa sổ hay khẩu súng", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L11"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Chris là người có tham vọng và lạc quan", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Chris không dễ bị mất kiểm soát", props: {trang_thai: "suy_doan", nguon_chunk: ["21_brad#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Nghe Chris kể rằng Chris và Danie đang lên kế hoạch đi du lịch cùng nhau", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Nghe Chris kể rằng những lúc Danie say thì hai người hay to tiếng với nhau", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Nghe Chris kể rằng Chris luôn ở bên chăm sóc Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Chris và Danie yêu nhau sâu đậm", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Không tin Chris từng đánh Danie và cho rằng đó là lời đồn của hàng xóm", props: {trang_thai: "suy_doan", nguon_chunk: ["21_brad#L11"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Chỉ gặp Danie thông qua Chris nên biết rất ít về Danie khi không có Chris", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L12"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Không tin Chris giết Danie rồi tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["21_brad#L13"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Không biết chi tiết hiện trường, pháp y, cửa sổ hay giờ của hai tiếng súng", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L14"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Không biết Chris có giữ súng hay không", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L15"], mo_khoa: [], phu_dinh: false}},
  {tu: "Jack", den: "Thấy Chris và Danie đã uống khá nhiều rượu nhưng không cãi nhau", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L7"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Jack", den: "Không nhìn thấy ai chụp tấm ảnh chiếc xe của mình vì trời mưa và tối", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L8"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Jack", den: "Mình chỉ ghé xem xe và không liên quan gì đến vụ án", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L9"], mo_khoa: ["jack-anh"], phu_dinh: false}},
  {tu: "Jack", den: "Sợ bị nghi ngờ vì có thể là người ngoài cuối cùng đã gặp Chris và Danie khi họ còn sống", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L10"], mo_khoa: ["jack-anh"], phu_dinh: false}},
  {tu: "Jack", den: "Không biết ai đã chụp tấm ảnh chiếc xe của mình trước nhà Chris", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L11"], mo_khoa: ["jack-anh"], phu_dinh: false}},
  {tu: "Jack", den: "Đã về tiệm sau 20:50 nên không biết chuyện xảy ra sau đó và không nghe tiếng súng", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L12"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Jack", den: "Không biết chi tiết hiện trường hay kết quả pháp y", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L13"], mo_khoa: [], phu_dinh: false}},
  {tu: "Người dân khu phố", den: "Tối qua có hai tiếng súng nhưng không rõ giờ", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Người dân khu phố", den: "Chris và Danie khóa mình trong nhà vì hay cãi nhau", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Người dân khu phố", den: "Chris từng đánh Danie", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Người dân khu phố", den: "Chris đã giết Danie rồi tự sát", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thomas", den: "Không biết chi tiết hiện trường, kết quả pháp y, chiếc cửa sổ hay khẩu súng", props: {trang_thai: "loi_khai", nguon_chunk: ["30_tin-don-khu-pho#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Daniel", den: "Không biết chi tiết hiện trường, kết quả pháp y, chiếc cửa sổ hay khẩu súng", props: {trang_thai: "loi_khai", nguon_chunk: ["30_tin-don-khu-pho#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thomas", den: "Kể lại tin đồn Chris từng đánh Danie như một chuyện chắc chắn", props: {trang_thai: "tin_don", nguon_chunk: ["31_thomas#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thomas", den: "Người trong khu ai cũng nói Chris đánh Danie nhưng không nêu được ai tận mắt thấy", props: {trang_thai: "tin_don", nguon_chunk: ["31_thomas#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thomas", den: "Biết Johny là cậu thanh niên hay đi chụp ảnh trong khu phố", props: {trang_thai: "loi_khai", nguon_chunk: ["31_thomas#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Daniel", den: "Nghe nói Chris từng đánh Danie và kể lại như một lời đồn chứ không khẳng định", props: {trang_thai: "tin_don", nguon_chunk: ["32_daniel#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Nhận ra người chơi là thám tử vì đã thấy người chơi ở hiện trường", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Làm rơi mấy tấm ảnh, lúng túng và cảm ơn người chơi đã nhặt giúp", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Mình tình cờ chụp trúng nhà Chris và không để ý đến chiếc xe trong ảnh", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L3"], mo_khoa: ["johny-anh"], phu_dinh: false}},
  {tu: "Johny", den: "Tối qua mình ở nhà xem bóng", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Giữ lời khai rằng lúc 21:00 mình đang ở nhà xem bóng", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Né tránh câu hỏi về cha mẹ và nói bà đã kể rồi thì thôi", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Mình chụp phong cảnh mưa vì khu nhà Chris đẹp", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L9"], mo_khoa: ["johny-anh"], phu_dinh: false}},
  {tu: "Johny", den: "Vẫn giữ lời khai ban đầu rằng mình ở nhà xem bóng khi vụ án xảy ra", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Lúng túng khi bị chỉ ra trận bóng đã hết lúc 20:30 mà ảnh 20:58 vẫn chiếu bóng, và nói chắc là xem lại hoặc đồng hồ hỏng", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L11"], mo_khoa: ["johny-mau-thuan-bong"], phu_dinh: false}},
  {tu: "Johny", den: "Lúng túng khi bị chỉ ra xe của Jack chỉ đậu trước nhà Chris từ 20:40 đến 20:50, và nói mình chụp ảnh đó từ hôm khác", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L12"], mo_khoa: ["johny-mau-thuan-xe"], phu_dinh: false}},
  {tu: "Johny", den: "Im lặng và đổi chủ đề khi bị nói rằng bà Margaret thấy đồng hồ phòng khách chạy nhanh 30 phút", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L13"], mo_khoa: ["johny-mau-thuan-dong-ho"], phu_dinh: false}},
  {tu: "Johny", den: "Mất bình tĩnh khi bị nói hiện trường giống hệt chuyện của cha mẹ mình: 15 phút giữa hai phát súng, bắn vào bụng và súng ở tay trái", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L14"], mo_khoa: ["johny-mau-thuan-hien-truong"], phu_dinh: false}},
  {tu: "Margaret", den: "12 năm trước Robert bắn Ellen vào bụng ở cự ly gần rồi khoảng 15 phút sau tự bắn vào đầu", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L4"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Margaret", den: "Cảnh sát năm đó kết luận Robert giết vợ rồi tự sát và đóng hồ sơ rất nhanh", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L5"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Margaret", den: "Nghe kể rằng Johny trốn trong tủ quần áo, nghe cả hai tiếng súng và đếm từng phút ở giữa", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L6"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Margaret", den: "Nghe kể rằng chính Johny tìm thấy xác cha mẹ vào sáng hôm sau", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L7"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Margaret", den: "Johny từng nói với Margaret rằng trong 15 phút đó, nếu có ai làm gì thì mẹ đã không chết", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L9"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Margaret", den: "Johny từng nói với Margaret rằng mẹ cũng có lỗi vì cứ ở lại bao che cho ông ta", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L10"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Margaret", den: "Vài tháng nay Johny hay ra ngoài buổi tối, về nhà ướt mưa và thức khuya rửa ảnh trong phòng", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L11"], mo_khoa: ["margaret-johny-gan-day"], phu_dinh: false}},
  {tu: "Margaret", den: "Johny nhắc nhiều đến một cái nhà có tiếng cãi nhau gần đây và nói nó giống hệt nhà mình ngày xưa", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L12"], mo_khoa: ["margaret-johny-gan-day"], phu_dinh: false}},
  {tu: "Margaret", den: "Johny từng nói với Margaret rằng những nhà như thế rồi cũng kết thúc như bố mẹ cháu, không ai làm gì cả", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L13"], mo_khoa: ["margaret-johny-gan-day"], phu_dinh: false}},
  {tu: "Margaret", den: "Uống thuốc ngủ và đi ngủ trước 20:30 nên không biết Johny có ở nhà lúc 21:00 hay không", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L15"], mo_khoa: ["margaret-toi-qua"], phu_dinh: false}},
  {tu: "Margaret", den: "Thấy đồng hồ phòng khách chạy nhanh khoảng 30 phút, đã chỉnh lại, và Johny nói chắc là hết pin", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L16"], mo_khoa: ["margaret-dong-ho"], phu_dinh: false}},
  {tu: "Margaret", den: "Tin Johny là đứa cháu ngoan chỉ bị tổn thương vì chuyện cũ", props: {trang_thai: "suy_doan", nguon_chunk: ["41_margaret#L17"], mo_khoa: [], phu_dinh: false}},
  {tu: "Margaret", den: "Chỉ nghe nói có một vụ án mạng trong khu phố và không biết chi tiết pháp y hay hiện trường", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L18"], mo_khoa: [], phu_dinh: false}},
  {tu: "Margaret", den: "Không biết cái nhà có tiếng cãi nhau mà Johny nhắc là nhà nào cụ thể", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L19"], mo_khoa: ["margaret-johny-gan-day"], phu_dinh: false}},
  {tu: "Margaret", den: "Thấy đôi găng tay trên bàn của Johny nhưng không để ý nó dùng để làm gì", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L20"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:KHAI_RANG]->(b)
SET r += row.props;

UNWIND [
  {tu: "Jack", den: "Tiệm sửa xe của Jack", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L2"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:LAM_CHU]->(b)
SET r += row.props;

UNWIND [
  {tu: "Tấm ảnh có đồng hồ của Johny", den: "Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L7"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:LA_BANG_CHUNG_NGOAI_PHAM_CHO]->(b)
SET r += row.props;

UNWIND [
  {tu: "Ba mẹ Johny", den: "Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L8", "41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:LA_CHA_ME_CUA]->(b)
SET r += row.props;

UNWIND [
  {tu: "Jack", den: "Ngôi nhà nạn nhân", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L3"], mo_khoa: ["jack-anh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:LA_KHACH_CUA]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chris", den: "Vụ án mạng đêm qua", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L1", "11_michael#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Vụ án mạng đêm qua", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L1", "11_michael#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Ellen", den: "Vụ án của ba mẹ Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L4"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:LA_NAN_NHAN_TRONG]->(b)
SET r += row.props;

UNWIND [
  {tu: "Margaret", den: "Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L5", "41_margaret#L1"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:LA_ONG_BA_CUA]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chốt cửa sổ", den: "Giả thuyết có người thứ ba tại hiện trường", props: {trang_thai: "suy_doan", nguon_chunk: ["11_michael#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "Vết cháy và tóc cháy trên thi thể Danie", den: "Danie bị bắn", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Vết đạn xuyên bụng Danie", den: "Danie bị bắn", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Vết đạn ở thái dương phải của Chris", den: "Chris bị bắn vào đầu", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Vết thoát đạn bên trái đầu Chris", den: "Chris bị bắn vào đầu", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L7"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:MANH_MOI_CHO]->(b)
SET r += row.props;

UNWIND [
  {tu: "Thấy trên tay Danie không có dấu ẩu đả và không có dấu hiệu cầm súng", den: "Giả thuyết Danie tự sát hoặc chống cự", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thấy dấu vân tay của Chris trên khẩu súng rõ và gọn bất thường, như thể súng được ấn vào tay Chris", den: "Giả thuyết Chris tự bắn mình", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Một người tự bắn bằng tay trái rất khó tạo ra vết đạn ở thái dương phải", den: "Giả thuyết Chris tự bắn mình", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Nếu Chris thuận tay phải thì giả thuyết Chris tự sát càng khó đứng vững", den: "Giả thuyết Chris tự bắn mình", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L16"], mo_khoa: ["edward-tay-phai"], phu_dinh: false}},
  {tu: "Chris không dễ bị mất kiểm soát", den: "Giả thuyết Chris mất kiểm soát", props: {trang_thai: "suy_doan", nguon_chunk: ["21_brad#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Nghe Chris kể rằng Chris và Danie đang lên kế hoạch đi du lịch cùng nhau", den: "Giả thuyết cặp đôi Chris–Danie bất hòa", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris và Danie yêu nhau sâu đậm", den: "Giả thuyết cặp đôi Chris–Danie bất hòa", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Không tin Chris từng đánh Danie và cho rằng đó là lời đồn của hàng xóm", den: "Giả thuyết Chris mất kiểm soát", props: {trang_thai: "suy_doan", nguon_chunk: ["21_brad#L11"], mo_khoa: [], phu_dinh: false}},
  {tu: "Không tin Chris giết Danie rồi tự sát", den: "Giả thuyết giết người rồi tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["21_brad#L13"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:MAU_THUAN]->(b)
SET r += row.props;

UNWIND [
  {tu: "Ngôi nhà nạn nhân", den: "Khu phố", props: {trang_thai: "xac_nhan", nguon_chunk: ["00_boi-canh-chung#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Ngăn kéo tủ đầu giường", den: "Ngôi nhà nạn nhân", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L4", "11_michael#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chốt cửa sổ", den: "Cửa sổ", props: {trang_thai: "xac_nhan", nguon_chunk: ["11_michael#L5"], mo_khoa: [], phu_dinh: false}},
  {tu: "Bệ cửa sổ", den: "Cửa sổ", props: {trang_thai: "xac_nhan", nguon_chunk: ["12_edward#L13"], mo_khoa: [], phu_dinh: false}},
  {tu: "Lúc 21:00", den: "Đêm xảy ra án mạng", props: {trang_thai: "xac_nhan", nguon_chunk: ["20_wills#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Lúc 21:15", den: "Đêm xảy ra án mạng", props: {trang_thai: "xac_nhan", nguon_chunk: ["20_wills#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Khoảng 20:40–20:50", den: "Đêm xảy ra án mạng", props: {trang_thai: "xac_nhan", nguon_chunk: ["22_jack#L4"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Trước 20:30 đêm án mạng", den: "Đêm xảy ra án mạng", props: {trang_thai: "xac_nhan", nguon_chunk: ["41_margaret#L15"], mo_khoa: ["margaret-toi-qua"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:NAM_TRONG]->(b)
SET r += row.props;

UNWIND [
  {tu: "Brad", den: "Chris", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Brad", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Brad", den: "Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L12"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Brad", props: {trang_thai: "loi_khai", nguon_chunk: ["21_brad#L12"], mo_khoa: [], phu_dinh: false}},
  {tu: "Jack", den: "Chris", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris", den: "Jack", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Jack", den: "Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Jack", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L1"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:QUEN_BIET]->(b)
SET r += row.props;

UNWIND [
  {tu: "Cặp đôi Chris–Danie", den: "Ngôi nhà nạn nhân", props: {trang_thai: "xac_nhan", nguon_chunk: ["20_wills#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Nhà của Wills", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Cặp đôi Chris–Danie", den: "Khu phố", props: {trang_thai: "loi_khai", nguon_chunk: ["30_tin-don-khu-pho#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Nhà Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L5", "41_margaret#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Margaret", den: "Nhà Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L5", "41_margaret#L1"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:SONG_TAI]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chris", den: "Khẩu súng", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L4", "11_michael#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Cặp đôi Chris–Danie", den: "Xe của cặp đôi Chris–Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Jack", den: "Xe của Jack", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Máy ảnh của Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L3", "41_margaret#L8"], mo_khoa: ["johny-anh", "margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Johny", den: "Bài báo cũ về vụ án năm xưa", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L8"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:SO_HUU]->(b)
SET r += row.props;

UNWIND [
  {tu: "Jack", den: "Xe của cặp đôi Chris–Danie", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L1"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:SUA_CHUA]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chris", den: "Cặp đôi Chris–Danie", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L1", "11_michael#L1", "20_wills#L1", "21_brad#L1", "30_tin-don-khu-pho#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie", den: "Cặp đôi Chris–Danie", props: {trang_thai: "xac_nhan", nguon_chunk: ["10_james#L1", "11_michael#L1", "20_wills#L1", "21_brad#L1", "30_tin-don-khu-pho#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Wills", den: "Người dân khu phố", props: {trang_thai: "xac_nhan", nguon_chunk: ["20_wills#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Thomas", den: "Người dân khu phố", props: {trang_thai: "xac_nhan", nguon_chunk: ["30_tin-don-khu-pho#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Daniel", den: "Người dân khu phố", props: {trang_thai: "xac_nhan", nguon_chunk: ["30_tin-don-khu-pho#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Johny", den: "Gia đình Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L5", "41_margaret#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Margaret", den: "Gia đình Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L5", "41_margaret#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Ellen", den: "Gia đình Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Robert", den: "Ba mẹ Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Ellen", den: "Ba mẹ Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Robert", den: "Gia đình Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L2"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:THANH_VIEN_CUA]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chris giết Danie rồi sau đó Chris tự sát", den: "Giả thuyết giết người rồi tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L6"], mo_khoa: [], phu_dinh: false}},
  {tu: "Dựa vào khẩu súng của Chris, dấu vân tay của Chris trên súng và lời hàng xóm về những lần cãi nhau để kết luận tự sát", den: "Giả thuyết giết người rồi tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L7"], mo_khoa: [], phu_dinh: false}},
  {tu: "Cửa sổ là do nạn nhân mở ra rồi quên khóa lại", den: "Giả thuyết nạn nhân tự mở cửa sổ", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L8"], mo_khoa: [], phu_dinh: false}},
  {tu: "15 phút giữa hai tiếng súng là do Chris say rượu nên do dự rồi mới tự sát", den: "Giả thuyết giết người rồi tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["10_james#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Nghi ngờ nhưng không khẳng định Chris giết Danie rồi tự sát", den: "Giả thuyết giết người rồi tự sát", props: {trang_thai: "suy_doan", nguon_chunk: ["11_michael#L9"], mo_khoa: [], phu_dinh: false}},
  {tu: "Cửa sổ có thể do kẻ đột nhập nhưng cũng có thể nạn nhân mở cho mát", den: "Giả thuyết có người thứ ba tại hiện trường", props: {trang_thai: "suy_doan", nguon_chunk: ["11_michael#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Cửa sổ có thể do kẻ đột nhập nhưng cũng có thể nạn nhân mở cho mát", den: "Giả thuyết nạn nhân tự mở cửa sổ", props: {trang_thai: "suy_doan", nguon_chunk: ["11_michael#L10"], mo_khoa: [], phu_dinh: false}},
  {tu: "Các dấu vết phù hợp với khả năng có người khác ở hiện trường nhưng không tự kết luận có người thứ ba", den: "Giả thuyết có người thứ ba tại hiện trường", props: {trang_thai: "suy_doan", nguon_chunk: ["12_edward#L15"], mo_khoa: [], phu_dinh: false}},
  {tu: "Nghe tiếng Chris và Danie to tiếng với nhau gần như mỗi tối", den: "Giả thuyết cặp đôi Chris–Danie bất hòa", props: {trang_thai: "loi_khai", nguon_chunk: ["20_wills#L2"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris và Danie khóa mình trong nhà vì hay cãi nhau", den: "Giả thuyết cặp đôi Chris–Danie bất hòa", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris từng đánh Danie", den: "Giả thuyết Chris mất kiểm soát", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris đã giết Danie rồi tự sát", den: "Giả thuyết giết người rồi tự sát", props: {trang_thai: "tin_don", nguon_chunk: ["30_tin-don-khu-pho#L5"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:UNG_HO]->(b)
SET r += row.props;

UNWIND [
  {tu: "Chiếc đồng hồ trong tấm ảnh của Johny", den: "Tấm ảnh có đồng hồ của Johny", props: {trang_thai: "loi_khai", nguon_chunk: ["40_johny#L7"], mo_khoa: [], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:XAC_DINH_THOI_DIEM_CUA]->(b)
SET r += row.props;

UNWIND [
  {tu: "Vụ án mạng đêm qua", den: "Ngôi nhà nạn nhân", props: {trang_thai: "xac_nhan", nguon_chunk: ["00_boi-canh-chung#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chuyến ghé nhà Chris của Jack", den: "Ngôi nhà nạn nhân", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L3"], mo_khoa: ["jack-anh"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:XAY_RA_TAI]->(b)
SET r += row.props;

UNWIND [
  {tu: "Vụ án mạng đêm qua", den: "Đêm xảy ra án mạng", props: {trang_thai: "xac_nhan", nguon_chunk: ["00_boi-canh-chung#L1"], mo_khoa: [], phu_dinh: false}},
  {tu: "Tiếng súng thứ nhất", den: "Lúc 21:00", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L2", "11_michael#L2", "20_wills#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Tiếng súng thứ hai", den: "Lúc 21:15", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L2", "11_michael#L2", "20_wills#L4"], mo_khoa: [], phu_dinh: false}},
  {tu: "Danie bị bắn", den: "Lúc 21:00", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L3", "11_michael#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chris bị bắn vào đầu", den: "Lúc 21:15", props: {trang_thai: "loi_khai", nguon_chunk: ["10_james#L3", "11_michael#L3"], mo_khoa: [], phu_dinh: false}},
  {tu: "Chuyến ghé nhà Chris của Jack", den: "Đêm xảy ra án mạng", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L3"], mo_khoa: ["jack-anh"], phu_dinh: false}},
  {tu: "Chuyến ghé nhà Chris của Jack", den: "Khoảng 20:40–20:50", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L4"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Xe của Jack", den: "Khoảng 20:40–20:50", props: {trang_thai: "loi_khai", nguon_chunk: ["22_jack#L5"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Tấm ảnh chiếc xe", den: "Khoảng 20:40–20:50", props: {trang_thai: "suy_doan", nguon_chunk: ["22_jack#L8"], mo_khoa: ["jack-gio"], phu_dinh: false}},
  {tu: "Vụ án của ba mẹ Johny", den: "Mười hai năm trước", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L4"], mo_khoa: ["margaret-gia-dinh"], phu_dinh: false}},
  {tu: "Ngày giỗ của Ellen", den: "Đêm xảy ra án mạng", props: {trang_thai: "loi_khai", nguon_chunk: ["41_margaret#L14"], mo_khoa: ["margaret-toi-qua"], phu_dinh: false}}
] AS row
MATCH (a:ThucThe {ten: row.tu})
MATCH (b:ThucThe {ten: row.den})
MERGE (a)-[r:XAY_RA_VAO]->(b)
SET r += row.props;

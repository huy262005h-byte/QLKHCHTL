using System.Threading.Tasks;

namespace BLL.Services
{
    public class AIService
    {
        public async Task<string> GetAIResponse(string userMessage)
        {
            await Task.Delay(1000); // Simulate network latency

            string msg = userMessage.ToLower();

            if (msg.Contains("chào") || msg.Contains("hello") || msg.Contains("hi"))
            {
                return "Chào bạn! Chúc bạn một ngày mua sắm vui vẻ. Tôi có thể giúp gì cho bạn?";
            }

            if (msg.Contains("giờ") || msg.Contains("mở cửa") || msg.Contains("đóng cửa"))
            {
                return "Cửa hàng mở cửa từ 7:00 sáng đến 22:00 tối tất cả các ngày trong tuần bạn nhé!";
            }

            if (msg.Contains("địa chỉ") || msg.Contains("ở đâu"))
            {
                return "Chúng tôi có cửa hàng tại 123 Đường ABC, Quận 1, TP.HCM.";
            }

            if (msg.Contains("điểm") || msg.Contains("tích lũy"))
            {
                return "Bạn sẽ được tích 1 điểm cho mỗi 10.000đ chi tiêu (hoặc theo cấu hình hiện tại). Điểm dùng để đổi quà hoặc nâng hạng thành viên.";
            }

            if (msg.Contains("đổi trả") || msg.Contains("bảo hành"))
            {
                return "Chính sách đổi trả: Trong vòng 7 ngày nếu sản phẩm có lỗi từ nhà sản xuất. Bạn nhớ mang theo hóa đơn nhé.";
            }

            if (msg.Contains("ưu đãi") || msg.Contains("khuyến mãi"))
            {
                return "Hiện tại đang có chương trình 'Giảm 20k cho đơn từ 200k'. Ngoài ra, hạng VIP được giảm thêm hóa đơn!";
            }
            
            if (msg.Contains("buồn") || msg.Contains("chán"))
            {
                return "Đừng buồn nhé! Hãy thử mua một chút đồ ngọt xem sao, chocolate giúp cải thiện tâm trạng rất tốt đấy!";
            }

            return "Xin lỗi, tôi chưa hiểu rõ ý bạn. Bạn có thể hỏi về giờ mở cửa, chính sách đổi trả, hoặc các ưu đãi hiện có được không?";
        }
    }
}

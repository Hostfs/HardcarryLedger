using System;

namespace HardCarryLedger.UI.Models
{
    public class LedgerEntry
    {
        public int Id { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string Type { get; set; } = "용병"; // 용병 or 인력거
        public long OriginalAmount { get; set; }
        public long Fee { get; set; }
        public long Fine { get; set; }
        public long SettlementAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public void Calculate()
        {
            if (Type == "용병")
            {
                // 용병: 50/50 정산, 벌금은 수수료의 50%
                SettlementAmount = OriginalAmount / 2;
                Fine = (long)(Fee * 0.5);
            }
            else if (Type == "인력거")
            {
                // 인력거: 20/80 정산 (사용자 20%), 벌금 0%
                SettlementAmount = (long)(OriginalAmount * 0.2);
                Fine = 0;
            }
        }
    }

    public class AuditLog
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

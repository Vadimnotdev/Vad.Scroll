using Vad.Scroll.Logic.Helper;
using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Spell
{
    public class LogicSpell
    {
        private int _spellType;
        private int _spellId;
        private int _levelIndex;
        private int _createTime;
        private int _materialCount;
        private int _showNewCount;
        private int _recentUseCount;
        private bool _newUpgradeAvailable;
        private bool _isShowNewIcon;

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, _spellType, _spellId);
            encoder.WriteVInt(_levelIndex);
            encoder.WriteVInt(_createTime);
            encoder.WriteVInt(_materialCount);
            encoder.WriteVInt(_showNewCount);
            encoder.WriteVInt(_recentUseCount);
            encoder.WriteBoolean(_newUpgradeAvailable);
            encoder.WriteBoolean(_isShowNewIcon);
        }

        public void SetSpellType(int type)
        {
            _spellType = type;
        }

        public void SetSpellId(int id)
        {
            _spellId = id;
        }

        public void SetLevelIndex(int index)
        {
            _levelIndex = index;
        }

        public void SetCreateTieme(int time)
        {
            _createTime = time;
        }

        public void SetMaterialCount(int count)
        {
            _materialCount = count;
        }

        public void SetShowNewCount(int count)
        {
            _showNewCount = count;
        }

        public void SetRecentUseCount(int count)
        {
            _recentUseCount = count;
        }

        public void SetNewUpgradeAvailable(bool isAvailable)
        {
            _newUpgradeAvailable = isAvailable;
        }

        public void SetIsShowNewIcon(bool isShowNewIcon)
        {
            _isShowNewIcon = isShowNewIcon;
        }
    }
}

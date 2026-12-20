using RevolutionShared.Rose.Data.NPC;

namespace RoseSandboxServer.Core.Entities
{
    public interface IDataEntity<T> where T : EntityData
    {
        T Data { get;}
    }
}

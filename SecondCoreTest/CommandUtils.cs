using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using SecondCore.Components;
[assembly: CommandMeta("", category: "test")]
namespace SecondCoreTest
{
    public interface ITestCommand
    {
        void Execute();
    }
    public class TestCommand : ITestCommand
    {
        public Action Action { get; set; }
        public void Execute()
        {
            Action?.Invoke();
        }
        public static CommandEngine<ITestCommand> Build(string category)
        {
            var commands = CommandMetaResolver.AutoResolve(true, category);
            CommandEngine<ITestCommand> cEngine = new CommandEngine<ITestCommand>();
            foreach (var command in commands)
            {
                if (!command.HasReferenceHandler)
                    continue;
                var flag = cEngine.Put(command);
                if (!flag && command.MemberInfo is Type type)
                {
                    if (typeof(Window).IsAssignableFrom(type))
                    {
                        var ctor = type.GetConstructor(Type.EmptyTypes);
                        if (ctor != null)
                        {
                            TestCommand useCommand = new TestCommand();
                            useCommand.Action = () => { (ctor.Invoke(null) as Window).Show(); };
                            cEngine.Put(command, useCommand);
                        }
                    }
                }
            }
            return cEngine;
        }
    }
}

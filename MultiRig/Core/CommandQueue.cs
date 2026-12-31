//------------------------------------------------------------------------------
//                               MultiRig.Net
//
//              Copyright (c) 2026 Klaus Schrödl, DF6NP
//
//  C# port of OmniRig 2.1, Copyright (c) 2020 Stephan Andratsch,
//  sponsored by HB9RYZ, based on OmniRig, Copyright (c) 2003
//  Alex Shovkoplyas, VE3NEA. Published under the GPL with the
//  permission of HB9RYZ.
//
//  This program is free software: you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation, either version 3 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program. If not, see <https://www.gnu.org/licenses/>.
//------------------------------------------------------------------------------

using System.Collections.Generic;
using MultiRig.Com;

namespace MultiRig.Core
{
    // Port of CmdQue.pas, extended by a priority order:
    // init / write commands  >  status commands  >  custom commands of the clients

    internal enum CommandKind { Init, Write, Status, Custom }
    internal enum ExchangePhase { Sending, Receiving, Idle }

    internal sealed class QueueItem
    {
        public byte[] Code;
        public CommandKind Kind;

        public RigParamX Param = RigParams.None;  // param of a write command
        public int Number;                        // ordinal number of an init or status command
        public MultiRigX CustSender;               // COM object that sent a custom command

        public int ReplyLength;
        public byte[] ReplyEnd;

        public bool NeedsReply
        {
            get { return ReplyLength > 0 || !ByteFuns.IsEmpty(ReplyEnd); }
        }
    }

    internal sealed class CommandQueue
    {
        private readonly List<QueueItem> _items = new List<QueueItem>();

        public ExchangePhase Phase = ExchangePhase.Idle;

        public int Count { get { return _items.Count; } }

        public QueueItem this[int index] { get { return _items[index]; } }

        public QueueItem CurrentCmd { get { return _items[0]; } }

        public void Clear()
        {
            _items.Clear();
        }

        /// <summary>Append at the end (init and custom commands).</summary>
        public QueueItem Add()
        {
            var item = new QueueItem();
            _items.Add(item);
            return item;
        }

        /// <summary>Write commands: insert in front of the first status or custom command
        /// (Items[0] is being worked on).</summary>
        public QueueItem AddBeforeStatusCommands()
        {
            return InsertBefore(k => k == CommandKind.Status || k == CommandKind.Custom);
        }

        /// <summary>Status commands: insert in front of the first custom command,
        /// so the polling of the rig cannot be starved by the clients.</summary>
        public QueueItem AddBeforeCustomCommands()
        {
            return InsertBefore(k => k == CommandKind.Custom);
        }

        private QueueItem InsertBefore(System.Func<CommandKind, bool> isLowerPriority)
        {
            int idx = _items.Count;
            for (int i = 1; i < _items.Count; i++)
            {
                if (isLowerPriority(_items[i].Kind))
                {
                    idx = i;
                    break;
                }
            }
            var item = new QueueItem();
            _items.Insert(idx, item);
            return item;
        }

        /// <summary>True if the same custom command of the same client is still waiting
        /// (Items[0] is being worked on and not counted).</summary>
        public bool HasPendingCustomCommand(MultiRigX sender, byte[] code)
        {
            for (int i = 1; i < _items.Count; i++)
            {
                QueueItem item = _items[i];
                if (item.Kind == CommandKind.Custom && item.CustSender == sender
                    && ByteFuns.BytesEqual(item.Code, code))
                    return true;
            }
            return false;
        }

        public bool HasStatusCommands()
        {
            foreach (QueueItem item in _items)
                if (item.Kind == CommandKind.Status)
                    return true;
            return false;
        }

        public void Delete(int index)
        {
            _items.RemoveAt(index);
        }
    }
}
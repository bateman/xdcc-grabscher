//
//  MessageForwarderTest.cs
//  This file is part of XG - XDCC Grabscher
//  http://www.larsformella.de/lang/en/portfolio/programme-software/xg
//
//  This program is free software; you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation; either version 2 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program; if not, write to the Free Software
//  Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA 02111-1307 USA
//

using System.Collections.Generic;
using NUnit.Framework;
using XG.Extensions;
using XG.Model.Domain;
using XG.Plugin.Webserver.V1;

namespace XG.Test.Plugin.Webserver.V1
{
	/// <summary>
	/// What the messages hub is told: bots change their packets by the thousand,
	/// the interface only follows the downloads and the bots' counts.
	/// </summary>
	[TestFixture]
	public class MessageForwarderTest
	{
		class Recorder : MessageForwarder
		{
			public readonly List<string> Queued = new List<string>();

			protected override void Enqueue(Message aMessage)
			{
				Queued.Add(aMessage.Name + " " + aMessage.Action);
			}

			public void Add(AObject aParent, AObject aObject)
			{
				ObjectAdded(this, new EventArgs<AObject, AObject>(aParent, aObject));
			}

			public void Remove(AObject aParent, AObject aObject)
			{
				ObjectRemoved(this, new EventArgs<AObject, AObject>(aParent, aObject));
			}

			public void Change(AObject aObject)
			{
				ObjectChanged(this, new EventArgs<AObject, string[]>(aObject, new[] { "Name" }));
			}
		}

		Recorder _forwarder;
		Channel _channel;
		Bot _bot;
		Packet _packet;

		[SetUp]
		public void SetUp()
		{
			_forwarder = new Recorder();
			var server = new Server { Name = "irc.test" };
			_channel = new Channel { Name = "#test" };
			server.AddChannel(_channel);
			_bot = new Bot { Name = "[XG]Bot" };
			_channel.AddBot(_bot);
			_packet = new Packet { Id = 7, Name = "Some.Show.S01E01.720p.mkv", Size = 1000 };
			_bot.AddPacket(_packet);
		}

		[Test]
		public void APacketThatIsNotDownloadedChangesInSilence()
		{
			_forwarder.Change(_packet);
			CollectionAssert.IsEmpty(_forwarder.Queued);
		}

		[Test]
		public void APacketThatIsDownloadedIsSent()
		{
			_packet.File = new File(_packet.Name, _packet.Size);
			_forwarder.Change(_packet);
			CollectionAssert.AreEqual(new[] { "packet updated" }, _forwarder.Queued);
		}

		[Test]
		public void AnAddedOrRemovedPacketIsABotUpdate()
		{
			_forwarder.Add(_bot, _packet);
			CollectionAssert.AreEqual(new[] { "bot updated" }, _forwarder.Queued);

			// a second update of the bot within a second waits for the throttle
			_forwarder.Remove(_bot, _packet);
			CollectionAssert.AreEqual(new[] { "bot updated" }, _forwarder.Queued);
		}

		[Test]
		public void ARemovedBotIsDeletedAndItsChannelUpdated()
		{
			_forwarder.Remove(_channel, _bot);
			CollectionAssert.AreEqual(new[] { "bot deleted", "channel updated" }, _forwarder.Queued);
		}
	}
}

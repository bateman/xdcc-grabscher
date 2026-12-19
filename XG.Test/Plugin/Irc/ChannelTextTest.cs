//
//  ChannelTextTest.cs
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

using System;
using NUnit.Framework;
using XG.Plugin.Irc;

namespace XG.Test.Plugin.Irc
{
	[TestFixture]
	public class ChannelTextTest
	{
		// every test its own server: a line is logged once a day per server, channel and nick
		static string Server()
		{
			return "irc." + Guid.NewGuid().ToString("N") + ".it";
		}

		[Test]
		public void BotLineTest()
		{
			string server = Server();
			string line = ":AraBa|Vetrine!vetrine@services.host PRIVMSG #arabafenice :\u0002Nuovo:\u0002 \u000304MobLand 1x05\u0003 disponibile";
			Assert.AreEqual(server + " #arabafenice <AraBa|Vetrine> privmsg: Nuovo: MobLand 1x05 disponibile", ChannelText.Format(server, line));
			Assert.IsNull(ChannelText.Format(server, line), "the same line again is not logged");
			Assert.IsNotNull(ChannelText.Format(server, line.Replace("1x05", "1x06")));
		}

		[Test]
		public void ReleaseNameFromAnyNickTest()
		{
			string server = Server();
			Assert.AreEqual(server + " #film <Vetrina> notice: New: Buddy.2026.WEBRip.ITA.AC3.x264-BmB.mkv",
				ChannelText.Format(server, ":Vetrina!v@h NOTICE #film :New: Buddy.2026.WEBRip.ITA.AC3.x264-BmB.mkv"));
			Assert.IsNotNull(ChannelText.Format(server, ":Vetrina!v@h PRIVMSG #film :\u0001ACTION ha aggiunto Alice in Borderland S01E02 iTA\u0001"));
		}

		[Test]
		public void ChatAndPrivateTest()
		{
			string server = Server();
			Assert.IsNull(ChannelText.Format(server, ":mario!m@h PRIVMSG #film :ciao a tutti, qualcuno ha visto il film?"), "chat");
			Assert.IsNull(ChannelText.Format(server, ":ArA|SerieTv|01!a@h PRIVMSG xg :** Sending you pack #1"), "a message to XG alone");
			Assert.IsNull(ChannelText.Format(server, ":ArA|SerieTv|01!a@h NOTICE xg :MobLand.1x05.ITA.mkv"), "a notice to XG alone");
			Assert.IsNull(ChannelText.Format(server, ":irc.server 353 xg = #film :a b c"), "server replies");
			Assert.IsNull(ChannelText.Format(server, ":ArA|SerieTv|01!a@h PRIVMSG #film :\u0002\u0003"), "nothing left after the colors");
			Assert.IsNull(ChannelText.Format(server, null));
		}
	}
}

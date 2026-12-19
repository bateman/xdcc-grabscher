//
//  SearchAnswer.cs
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
using XG.Model.Domain;
using XG.Plugin.Irc.Networks;

namespace XG.Plugin.Irc.Parser.Types.Info
{
	/// <summary>
	/// Hands the lines of a bot to the live search of its network, which only takes the
	/// answer of the bot it asked. Runs on the parser thread like the announcements.
	/// </summary>
	public class SearchAnswer : AParser
	{
		/// <summary>
		/// The live search of a server, null if its network has none.
		/// </summary>
		public Func<Server, BotSearch> FindSearch { get; set; }

		public override bool Parse(Message aMessage)
		{
			var find = FindSearch;
			if (find == null || aMessage.Channel == null)
			{
				return false;
			}
			var search = find(aMessage.Channel.Parent);
			return search != null && search.OnMessage(aMessage.Channel, aMessage.Nick, aMessage.Text);
		}
	}
}

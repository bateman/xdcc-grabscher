//
//  ChannelText.cs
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
using System.Collections.Generic;
using System.Text.RegularExpressions;
using log4net;

namespace XG.Plugin.Irc
{
	/// <summary>
	/// With XG_CHANNEL_TEXT=1, logs what is said in the channels that looks like a bot's: a nick
	/// with "|", or a release name in the text. Meant for a day, to see what a network's showcase
	/// posts before writing its regex. Each line once a day per server, channel and nick.
	/// </summary>
	public static class ChannelText
	{
		static readonly ILog Log = LogManager.GetLogger(typeof(ChannelText));
		static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(1);

		// :nick!user@host PRIVMSG #channel :text, or NOTICE; a CTCP ACTION is a PRIVMSG
		static readonly Regex Line = new Regex("^:([^!\\s]+)\\S*\\s+(PRIVMSG|NOTICE)\\s+([#&]\\S+)\\s+:(.*)$", RegexOptions.None, MatchTimeout);
		static readonly Regex Release = new Regex("(?i)\\b\\d{1,2}x\\d{2}\\b|\\bs\\d{2}e\\d{2}\\b|\\b(?:ita|italian)\\b|\\w+\\.\\w+\\.\\w+\\.\\w+", RegexOptions.None, MatchTimeout);
		static readonly Regex Blank = new Regex("[\\s\\p{C}]+", RegexOptions.None, MatchTimeout);
		const int MaxSeen = 50000;

		static readonly bool Enabled = Environment.GetEnvironmentVariable("XG_CHANNEL_TEXT") == "1";
		static readonly HashSet<string> Seen = new HashSet<string>();
		static DateTime _day = DateTime.Today;

		public static void Capture(string aServer, string aLine)
		{
			if (!Enabled)
			{
				return;
			}
			try
			{
				string text = Format(aServer, aLine);
				if (text != null)
				{
					Log.Info(text);
				}
			}
			catch (RegexMatchTimeoutException)
			{
			}
		}

		/// <summary>
		/// The log line for a raw IRC line, null when it is not said in a channel, looks like chat,
		/// or was logged today already.
		/// </summary>
		public static string Format(string aServer, string aLine)
		{
			var match = aLine == null ? null : Line.Match(aLine);
			if (match == null || !match.Success)
			{
				return null;
			}
			string nick = match.Groups[1].Value;
			string channel = match.Groups[3].Value;
			string text = Blank.Replace(Parser.Helper.RemoveSpecialIrcChars(match.Groups[4].Value), " ").Trim();
			if (text.Length == 0 || (!nick.Contains("|") && !Release.IsMatch(text)))
			{
				return null;
			}
			lock (Seen)
			{
				if (_day != DateTime.Today || Seen.Count >= MaxSeen)
				{
					Seen.Clear();
					_day = DateTime.Today;
				}
				if (!Seen.Add(aServer + " " + channel + " " + nick + " " + text))
				{
					return null;
				}
			}
			return aServer + " " + channel + " <" + nick + "> " + match.Groups[2].Value.ToLower() + ": " + text;
		}
	}
}

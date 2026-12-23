/*
*
* Copyright (C) 2025 Reid Campbell, MI0BOT, mi0bot@trom.uk 
* This program is free software; you can redistribute it and/or modify
* it under the terms of the GNU General Public License as published by
* the Free Software Foundation; either version 2 of the License, or
* (at your option) any later version.
*
* This program is distributed in the hope that it will be useful,
* but WITHOUT ANY WARRANTY; without even the implied warranty of
* MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
* GNU General Public License for more details.
*
* You should have received a copy of the GNU General Public License
* along with this program; if not, write to the Free Software
* Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA  02111-1307  USA
*/

// This module contains code to support the I/O Board used in the Hermes Lite 2 
// 
// 

using System;
using System.Threading;
using System.Threading.Tasks;
using Thetis;

namespace Thetis
{
	/// <summary>
	/// Summary description for I/O Board
	/// </summary>
	using System.Diagnostics;
    using Microsoft.Win32;
    using static Thetis.IOBoard;

    public class IOBoard
	{
		public enum Registers
		{
            HardwareVersion		= -1,
            REG_TX_FREQ_BYTE4	= 0,
			REG_TX_FREQ_BYTE3	= 1,
			REG_TX_FREQ_BYTE2	= 2,
			REG_TX_FREQ_BYTE1	= 3,	
			REG_TX_FREQ_BYTE0	= 4,
            REG_CONTROL			= 5,
            REG_INPUT_PINS		= 6,
            REG_ANTENNA_TUNER	= 7,
            REG_FAULT			= 8,
            REG_FIRMWARE_MAJOR	= 9,
			REG_FIRMWARE_MINOR	= 10,
            REG_RF_INPUTS		= 11,
            REG_FAN_SPEED		= 12,
            REG_FCODE_RX1		= 13,
			REG_FCODE_RX2		= 14,
			REG_FCODE_RX3		= 15,
			REG_FCODE_RX4		= 16,
			REG_FCODE_RX5		= 17,
            REG_FCODE_RX6		= 18,
            REG_FCODE_RX7		= 19,
            REG_FCODE_RX8		= 20,
            REG_FCODE_RX9		= 21,
            REG_FCODE_RX10		= 22,
            REG_FCODE_RX11		= 23,
            REG_FCODE_RX12		= 24,
            REG_ADC0_MSB		= 25,
			REG_ADC0_LSB		= 26,
			REG_ADC1_MSB		= 27,
			REG_ADC1_LSB		= 28,
			REG_ADC2_MSB		= 29,
			REG_ADC2_LSB		= 30,
            REG_ANTENNA			= 31,
            REG_OP_MODE			= 32,

            REG_STATUS			= 167,
            REG_IN_PINS			= 168,
			REG_OUT_PINS		= 169,
            GPIO_DIRECT_BASE	= 170
        }

        public enum HardwareVersion
		{
            Version_1 = 0x01,
        }

		private static IOBoard theSingleton = null; 
        private static Console console;
		public byte hardwareVersion { set;  get; } = 0;

		private byte[] registers = new byte[256];
		private int lastReadRequest = 0;
		private long currentFreq = 0;


        public static IOBoard getIOBoard(Console c) 
		{ 
			lock ( typeof(IOBoard) ) 
			{
				if ( theSingleton == null ) 
				{ 
					theSingleton = new IOBoard();
                    console = c;
				} 
			}
			return theSingleton; 
		} 
		public static IOBoard getIOBoard() 
		{ 
			lock ( typeof(IOBoard) ) 
			{
				if ( theSingleton == null ) 
				{ 
					theSingleton = new IOBoard(); 
				} 
			}
			return theSingleton; 
		}

		private IOBoard()
		{
            for (int i = 0; i < 256; i++)
            {
                registers[i] = 0;
            }
        }


        public byte readRequest(Registers readRequest)
		{
			byte returnCode = 0;

            if (readRequest == Registers.HardwareVersion)
			{
                returnCode = (byte)NetworkIO.I2CReadInitiate(1, 0x41, 0);	// Hardware version is stored at a different address 
			}																// in register 0
			else
			{
                returnCode = (byte)NetworkIO.I2CReadInitiate(1, 0x1d, (int)readRequest);
			}

			if (returnCode == 0)
				lastReadRequest = (int) readRequest;

			return returnCode;
        }

		public byte readResponse()
		{
			byte[] read_data = new byte[4];

            byte returnCode = (byte) NetworkIO.I2CResponse(read_data);

			if( returnCode == 0)
			{
				I2CDiag.CheckReply(lastReadRequest, read_data);		// VA2CST - I2C diag
				if (lastReadRequest == (int)Registers.HardwareVersion)
				{
                    hardwareVersion = read_data[3];
                    hardwareVersion &= 0x0f;                    // We are only interested in the first nibble - the upper nibble can change
                }
				else
				{
					registers[lastReadRequest+0] = read_data[3];
					registers[lastReadRequest+1] = read_data[2];
					registers[lastReadRequest+2] = read_data[1];
					registers[lastReadRequest+3] = read_data[0];
				}
			}

			return returnCode;
        }
		public byte readRegister(Registers readRequest)
		{
			return registers[(int)readRequest];
		}

        public void writeRequest(Registers writeRequest, byte writeData)
        {
			registers[(int) writeRequest] = writeData;

            I2CDiag.Write((int) writeRequest, NetworkIO.I2CWrite(1, 0x1d, (int) writeRequest, writeData));	// VA2CST - I2C diag: log the result only
        }

		public void setFrequency(long frequency)
		{
			if(currentFreq != frequency)
			{
                // Write frequency on bus 2 at address 0x1d into the five registers
                registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE4] = (byte)(frequency >> 32);
                registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE3] = (byte)(frequency >> 24);
                registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE2] = (byte)(frequency >> 16);
                registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE1] = (byte)(frequency >> 08);
                registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE0] = (byte)(frequency >> 00);

				I2CDiag.Write((int) IOBoard.Registers.REG_TX_FREQ_BYTE4, NetworkIO.I2CWrite(1, 0x1d, (int) IOBoard.Registers.REG_TX_FREQ_BYTE4, registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE4]));	// VA2CST - I2C diag
				I2CDiag.Write((int) IOBoard.Registers.REG_TX_FREQ_BYTE3, NetworkIO.I2CWrite(1, 0x1d, (int) IOBoard.Registers.REG_TX_FREQ_BYTE3, registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE3]));	// VA2CST - I2C diag
				I2CDiag.Write((int) IOBoard.Registers.REG_TX_FREQ_BYTE2, NetworkIO.I2CWrite(1, 0x1d, (int) IOBoard.Registers.REG_TX_FREQ_BYTE2, registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE2]));	// VA2CST - I2C diag
				I2CDiag.Write((int) IOBoard.Registers.REG_TX_FREQ_BYTE1, NetworkIO.I2CWrite(1, 0x1d, (int) IOBoard.Registers.REG_TX_FREQ_BYTE1, registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE1]));	// VA2CST - I2C diag
				I2CDiag.Write((int) IOBoard.Registers.REG_TX_FREQ_BYTE0, NetworkIO.I2CWrite(1, 0x1d, (int) IOBoard.Registers.REG_TX_FREQ_BYTE0, registers[(int)IOBoard.Registers.REG_TX_FREQ_BYTE0]));	// VA2CST - I2C diag

				currentFreq = frequency;
            }
        }
    }

	// VA2CST - I2C diag - begin
	// Test build only: measures the HL2 I2C traffic and writes it to a text file on the Desktop.
	// It never changes what is sent to the HL2 or the timing of the polling loop.
	public static class I2CDiag
	{
		private static readonly object _lock = new object();
		private static readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
		private static readonly string _file = System.IO.Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "VA2CST_i2c_diag.txt");

		private const int SUMMARY_MS = 60000;

		private static int _reads, _wait20, _wait50, _wait100, _noReply, _errors, _busy, _busyKey, _stops;
		private static int _writes, _refused, _hwTune;
		private static double _maxStart, _maxReply, _sumPeriod;
		private static int _periods;
		private static double _lastGood = -1;
		private static double _lastSummary;

		public static double Now { get { return _clock.Elapsed.TotalMilliseconds; } }

		private static void Line(string text)
		{
			try
			{
				System.IO.File.AppendAllText(_file,
					DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "  " + text + Environment.NewLine);
			}
			catch { }	// The log must never disturb the radio
		}

		public static void Start()
		{
			lock (_lock)
			{
				_reads = _wait20 = _wait50 = _wait100 = _noReply = _errors = _busy = _busyKey = _stops = 0;
				_writes = _refused = _hwTune = _periods = 0;
				_maxStart = _maxReply = _sumPeriod = 0;
				_lastGood = -1;
				_lastSummary = Now;
				Line("==== START  I2C diag 1 (no fix applied) ====");
			}
		}

		// The polling loop ended. normal = false when it gave up while the radio was still on
		public static void Stop(bool normal, string reason)
		{
			lock (_lock)
			{
				if (!normal) _stops++;
				Line((normal ? "STOP  " : "** POLLING GAVE UP **  ") + reason);
				Summary();
			}
		}

		// Time needed before a read was accepted by the queue (this is where a stalled queue shows)
		public static void ReadStarted(double since)
		{
			lock (_lock)
			{
				double ms = Now - since;
				_reads++;
				if (ms >= 100) _wait100++;
				else if (ms >= 50) _wait50++;
				else if (ms >= 20) _wait20++;
				if (ms > _maxStart) _maxStart = ms;
			}
		}

		// status: 0 = reply received, 1 = no reply in time, other = error
		public static void ReadFinished(double since, int status)
		{
			lock (_lock)
			{
				double now = Now;
				if (now - since > _maxReply) _maxReply = now - since;

				if (status == 0)
				{
					if (_lastGood >= 0) { _sumPeriod += now - _lastGood; _periods++; }
					_lastGood = now;
				}
				else if (status == 1) _noReply++;
				else _errors++;

				if (now - _lastSummary >= SUMMARY_MS) Summary();
			}
		}

		// A busy HL2 returns a copy of our request (0x07, 0x80 | address, register, data) instead of the register values
		public static void CheckReply(int register, byte[] d)
		{
			if (register != (int)IOBoard.Registers.REG_INPUT_PINS) return;
			if (d[0] != 0x07 || d[1] != 0x9d || d[2] != 0x06) return;

			lock (_lock)
			{
				bool key = (d[3] & 0x04) == 0;
				_busy++;
				if (key) _busyKey++;
				Line("** BUSY REPLY TAKEN AS DATA **  last byte 0x" + d[3].ToString("X2") + (key ? "  (looks like TUNE button pressed)" : ""));
			}
		}

		public static void Write(int register, int result)
		{
			lock (_lock)
			{
				_writes++;
				if (result != 0)
				{
					_refused++;
					Line("** WRITE REFUSED **  register " + register);
				}
			}
		}

		public static void HardwareTune()
		{
			lock (_lock)
			{
				_hwTune++;
				Line("Hardware TUNE button detected");
			}
		}

		private static void Summary()
		{
			_lastSummary = Now;
			Line("SUMMARY  reads " + _reads +
				" | wait to start: max " + _maxStart.ToString("F0") + " ms, 20-50 ms: " + _wait20 + ", 50-100 ms: " + _wait50 + ", over 100 ms: " + _wait100 +
				" | reply: max " + _maxReply.ToString("F0") + " ms, none: " + _noReply + ", errors: " + _errors +
				" | average time between reads " + (_periods > 0 ? (_sumPeriod / _periods).ToString("F0") : "-") + " ms" +
				" | writes " + _writes + ", refused " + _refused +
				" | busy replies " + _busy + " (as TUNE button: " + _busyKey + ")" +
				" | hardware TUNE " + _hwTune + " | gave up " + _stops);
		}
	}
	// VA2CST - I2C diag - end
}

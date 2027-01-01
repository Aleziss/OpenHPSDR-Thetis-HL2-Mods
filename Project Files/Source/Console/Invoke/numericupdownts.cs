//=================================================================
// numericupdownts.cs
//=================================================================
// This file implements a thread-safe NumericUpDown control based on the
// System.Windows.Forms.NumericUpDown class.
// Copyright (C) 2005  Eric Wachsmann
//
// This program is free software; you can redistribute it and/or
// modify it under the terms of the GNU General Public License
// as published by the Free Software Foundation; either version 2
// of the License, or (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program; if not, write to the Free Software
// Foundation, Inc., 59 Temple Place - Suite 330, Boston, MA  02111-1307, USA.
//
// You may contact us via email at: eric@flex-radio.com.
// Paper mail may be sent to: 
//    Eric Wachsmann C/O FlexRadio Systems, 8900 Marybank Dr., Austin, TX  78750, USA.
//=================================================================

using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices; // VA2CST - modern controls
using System.Runtime.Remoting;

namespace System.Windows.Forms
{
	public class NumericUpDownTS : NumericUpDown
	{
		#region Properties

		public new string AccessibleDefaultActionDescription
		{
			get { return base.AccessibleDefaultActionDescription; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlAccessibleDefaultActionDescription),
						new object[] { this, value });
				else base.AccessibleDefaultActionDescription = value;
			}
		}

		public new string AccessibleDescription
		{
			get { return base.AccessibleDescription; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlAccessibleDescription), new object[] {this, value});
				else base.AccessibleDescription = value;
			}
		}

		public new string AccessibleName
		{
			get { return base.AccessibleName; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlAccessibleName), new object[] {this, value});
				else base.AccessibleName = value;
			}
		}

		public new AccessibleRole AccessibleRole
		{
			get { return base.AccessibleRole; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlAccessibleRole), new object[] {this, value});
				else base.AccessibleRole = value;
			}
		}

		public new virtual Control ActiveControl
		{
			get { return base.ActiveControl; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetContainerControlActiveControl), new object[] {this, value});
				else base.ActiveControl = value;
			}
		}

		public new bool AllowDrop
		{
			get { return base.AllowDrop; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlAllowDrop), new object[] {this, value});
				else base.AllowDrop = value;
			}
		}

		public new AnchorStyles Anchor
		{
			get { return base.Anchor; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlAnchor), new object[] {this, value});
				else base.Anchor = value;
			}
		}

		public new virtual bool AutoScroll
		{
			get { return base.AutoScroll; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetScrollableControlAutoScroll), new object[] {this, value});
				else base.AutoScroll = value;
			}
		}

		public new System.Drawing.Size AutoScrollMargin
		{
			get { return base.AutoScrollMargin; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetScrollableControlAutoScrollMargin), new object[] {this, value});
				else base.AutoScrollMargin = value;
			}
		}

		public new System.Drawing.Size AutoScrollMinSize
		{
			get { return base.AutoScrollMinSize; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetScrollableControlAutoScrollMinSize), new object[] {this, value});
				else base.AutoScrollMinSize = value;
			}
		}

		public new System.Drawing.Point AutoScrollPosition
		{
			get { return base.AutoScrollPosition; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetScrollableControlAutoScrollPosition), new object[] {this, value});
				else base.AutoScrollPosition = value;
			}
		}
		
		public new Color BackColor
		{
			get { return base.BackColor; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlBackColor), new object[] {this, value});
				else base.BackColor = value;
			}
		}

		public new virtual Image BackgroundImage
		{
			get { return base.BackgroundImage; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlBackgroundImage), new object[] {this, value});
				else base.BackgroundImage = value;
			}
		}

		public new virtual BindingContext BindingContext
		{
			get { return base.BindingContext; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlBindingContext),
						new object[] { this, value });
				else base.BindingContext = value;
			}
		}

		public new BorderStyle BorderStyle
		{
			get { return base.BorderStyle; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetUpDownBaseBorderStyle), new object[] {this, value});
				else base.BorderStyle = value;
			}
		}

		public new Rectangle Bounds
		{
			get { return base.Bounds; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlBounds),
						new object[] { this, value });
				else base.Bounds = value;
			}
		}

		public new bool Capture
		{
			get { return base.Capture; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlCapture),
						new object[] { this, value });
				else base.Capture = value;
			}
		}

		public new bool CausesValidation
		{
			get { return base.CausesValidation; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlCausesValidation), new object[] {this, value});
				else base.CausesValidation = value;
			}
		}

		public new System.Drawing.Size ClientSize
		{
			get { return base.ClientSize; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlClientSize),
						new object[] { this, value });
				else base.ClientSize = value;
			}
		}

		public new ContextMenuStrip ContextMenuStrip
		{
			get { return base.ContextMenuStrip; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlContextMenuStrip), new object[] {this, value});
				else base.ContextMenuStrip = value;
			}
		}

		public new Cursor Cursor
		{
			get { return base.Cursor; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlCursor), new object[] {this, value});
				else base.Cursor = value;
			}
		}

		public new int DecimalPlaces
		{
			get { return base.DecimalPlaces; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownDecimalPlaces), new object[] {this, value});
				else base.DecimalPlaces = value;
			}
		}

		public new DockStyle Dock
		{
			get { return base.Dock; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlDock), new object[] {this, value});
				else base.Dock = value;
			}
		}

		public new bool Enabled
		{
			get { return base.Enabled; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlEnabled), new object[] {this, value});
				else base.Enabled = value;
			}
		}

		public new Font Font
		{
			get { return base.Font; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlFont), new object[] {this, value});
				else base.Font = value;
			}
		}

		public new Color ForeColor
		{
			get { return base.ForeColor; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlForeColor), new object[] {this, value});
				else base.ForeColor = value;
			}
		}

		public new int Height
		{
			get { return base.Height; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlHeight), new object[] {this, value});
				else base.Height = value;
			}
		}

		public new bool Hexadecimal
		{
			get { return base.Hexadecimal; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownHexadecimal), new object[] {this, value});
				else base.Hexadecimal = value;
			}
		}

		public new ImeMode ImeMode
		{
			get { return base.ImeMode; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlImeMode), new object[] {this, value});
				else base.ImeMode = value;
			}
		}

		public new decimal Increment
		{
			get { return base.Increment; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownIncrement), new object[] {this, value});
				else base.Increment = value;
			}
		}

		public new bool InterceptArrowKeys
		{
			get { return base.InterceptArrowKeys; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetUpDownBaseInterceptArrowKeys), new object[] {this, value});
				else base.InterceptArrowKeys = value;
			}
		}

		public new bool IsAccessible
		{
			get { return base.IsAccessible; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlIsAccessible), new object[] {this, value});
				else base.IsAccessible = value;
			}
		}

		public new int Left
		{
			get { return base.Left; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlLeft), new object[] { this, value });
				else base.Left = value;
			}
		}

		public new System.Drawing.Point Location
		{
			get { return base.Location; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlLocation), new object[] {this, value});
				else base.Location = value;
			}
		}

		public new decimal Maximum
		{
			get { return base.Maximum; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownMaximum), new object[] {this, value});
				else base.Maximum = value;
			}
		}

		public new decimal Minimum
		{
			get { return base.Minimum; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownMinimum), new object[] {this, value});
				else base.Minimum = value;
			}
		}

		public new string Name
		{
			get { return base.Name; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlName), new object[] {this, value});
				else base.Name = value;
			}
		}

		public new Control Parent
		{
			get { return base.Parent; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlParent), new object[] {this, value});
				else base.Parent = value;
			}
		}

		public new bool ReadOnly
		{
			get { return base.ReadOnly; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetUpDownBaseReadOnly), new object[] {this, value});
				else base.ReadOnly = value;
			}
		}

		public new Region Region
		{
			get { return base.Region; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlRegion), new object[] {this, value});
				else base.Region = value;
			}
		}

		public new RightToLeft RightToLeft
		{
			get { return base.RightToLeft; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlRightToLeft), new object[] {this, value});
				else base.RightToLeft = value;
			}
		}

		public new ISite Site
		{
			get { return base.Site; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlSite), new object[] {this, value});
				else base.Site = value;
			}
		}

		public new System.Drawing.Size Size
		{
			get { return base.Size; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlSize), new object[] {this, value});
				else base.Size = value;
			}
		}

		public new int TabIndex
		{
			get { return base.TabIndex; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlTabIndex), new object[] {this, value});
				else base.TabIndex = value;
			}
		}

		public new bool TabStop
		{
			get { return base.TabStop; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlTabStop), new object[] {this, value});
				else base.TabStop = value;
			}
		}

		public new object Tag
		{
			get { return base.Tag; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlTag), new object[] {this, value});
				else base.Tag = value;
			}
		}

		public new string Text
		{
			get { return base.Text; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownText), new object[] {this, value});
				else base.Text = value;
			}
		}

		public new virtual HorizontalAlignment TextAlign
		{
			get { return base.TextAlign; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetUpDownBaseTextAlign), new object[] {this, value});
				else base.TextAlign = value;
			}
		}

		public new bool ThousandsSeparator
		{
			get { return base.ThousandsSeparator; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownThousandsSeparator), new object[] {this, value});
				else base.ThousandsSeparator = value;
			}
		}

		public new int Top
		{
			get { return base.Top; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlTop), new object[] {this, value});
				else base.Top = value;
			}
		}

		public new LeftRightAlignment UpDownAlign
		{
			get { return base.UpDownAlign; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetUpDownBaseUpDownAlign), new object[] {this, value});
				else base.UpDownAlign = value;
			}
		}

		public new decimal Value
		{
			get { return base.Value; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetNumericUpDownValue), new object[] {this, value});
				else base.Value = value;
			}
		}

		public new bool Visible
		{
			get { return base.Visible; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlVisible), new object[] {this, value});
				else base.Visible = value;
			}
		}

		public new int Width
		{
			get { return base.Width; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetControlWidth), new object[] {this, value});
				else base.Width = value;
			}
		}

		#endregion

		#region Functions

		public new void BringToFront()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.BringToFront));
			else base.BringToFront();
		}

		public new bool Contains(Control ctl)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlContains),
					new object[] {this, new object[] {ctl}});
				return (bool)this.EndInvoke(result);
			}
			else return base.Contains(ctl);
		}

		public new void CreateControl()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.CreateControl));
			else base.CreateControl();
		}

		public new Graphics CreateGraphics()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlCreateGraphics),
					new object[] { this, new object[] { null }});
				return (Graphics)this.EndInvoke(result);
			}
			else return base.CreateGraphics();
		}

		//public new virtual ObjRef CreateObjRef(Type requestedType)
		//{
		//	if(base.InvokeRequired)
		//	{
		//		IAsyncResult result = this.BeginInvoke(
		//			new UI.CtrlRetFunc(UI.CallMarshalByRefObjectCreateObjRef),
		//			new object[] { this, new object[] { requestedType }});
		//		return (ObjRef)this.EndInvoke(result);
		//	}
		//	else return base.CreateObjRef(requestedType);
		//}

		public new virtual void Dispose()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Dispose));
			else base.Dispose();
		}

		public new DragDropEffects DoDragDrop(object data, DragDropEffects allowedEffects)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlDoDragDrop),
					new object[] { this, new object[] { data, allowedEffects }});
				return (DragDropEffects)this.EndInvoke(result);
			}
			else return base.DoDragDrop(data, allowedEffects);
		}

		public override void DownButton()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.DownButton));
			else base.DownButton();
		}

		public new virtual object Equals(object obj)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallObjectEquals),
					new object[] { this, new object[] {obj}});
				return this.EndInvoke(result);
			}
			else return base.Equals(obj);
		}

		public new Form FindForm()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlFindForm),
					new object[] { this, new object[] {null}});
				return (Form)this.EndInvoke(result);
			}
			else return base.FindForm();
		}

		public new bool Focus()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlFocus),
					new object[] { this, new object[] {null}});
				return (bool)this.EndInvoke(result);
			}
			else return base.Focus();
		}

		public new Control GetChildAtPoint(System.Drawing.Point pt)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlGetChildAtPoint),
					new object[] { this, new object[] {pt}});
				return (Control)this.EndInvoke(result);
			}
			else return base.GetChildAtPoint(pt);
		}

		public new IContainerControl GetContainerControl()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlGetContainerControl),
					new object[] { this, new object[] {}});
				return (IContainerControl)this.EndInvoke(result);
			}
			else return base.GetContainerControl();
		}
        
		public new virtual int GetHashCode()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallObjectGetHashCode),
					new object[] { this, new object[] {}});
				return (int)this.EndInvoke(result);
			}
			else return base.GetHashCode();
		}

		public new virtual object GetLifetimeService()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallMarshalByRefObjectGetLifetimeService),
					new object[] { this, new object[] {}});
				return this.EndInvoke(result);
			}
			else return base.GetLifetimeService();
		}

		public new Control GetNextControl(Control ctl, bool forward)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlGetNextControl),
					new object[] { this, new object[] { ctl, forward }});
				return (Control)this.EndInvoke(result);
			}
			else return base.GetNextControl(ctl, forward);
		}

		public new Type GetType()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallObjectGetType),
					new object[] { this, new object[] {}});
				return (Type)this.EndInvoke(result);
			}
			else return base.GetType();
		}

		public new void Hide()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Hide));
			else base.Hide();
		}

		public new virtual object InitializeLifetimeService()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallMarshalByRefObjectInitializeLifetimeService),
					new object[] { this, new object[] {}});
				return this.EndInvoke(result);
			}
			else return base.InitializeLifetimeService();
		}

		public new void Invalidate()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Invalidate));
			else base.Invalidate();
		}

		public new void Invalidate(bool invalidateChildren)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlInvalidate),
					new object[] { this, new object[] {invalidateChildren}});
			}
			else base.Invalidate(invalidateChildren);
		}

		public new void Invalidate(Rectangle rc)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlInvalidate),
					new object[] { this, new object[] {rc}});
			}
			else base.Invalidate(rc);
		}

		public new void Invalidate(Region region)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlInvalidate),
					new object[] { this, new object[] {region}});
			}
			else base.Invalidate(region);
		}

		public new void Invalidate(Rectangle rc, bool invalidateChildren)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlInvalidate),
					new object[] { this, new object[] { rc, invalidateChildren }});
			}
			else base.Invalidate(rc, invalidateChildren);
		}

		public new void Invalidate(Region region, bool invalidateChildren)
		{
			if(base.InvokeRequired)
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlInvalidate),
					new object[] { this, new object[] { region, invalidateChildren }});
			else base.Invalidate(region, invalidateChildren);
		}

		public new void PerformLayout()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.PerformLayout));
			else base.PerformLayout();
		}

		public new void PerformLayout(Control affectedControl, string affectedProperty)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlPerformLayout),
					new object[] { this, new object[] { affectedControl, affectedProperty }});
			}
			else base.PerformLayout(affectedControl, affectedProperty);
		}

		public new System.Drawing.Point PointToClient(System.Drawing.Point p)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlPointToClient),
					new object[] { this, new object[] {p}});
				return (System.Drawing.Point)this.EndInvoke(result);
			}
			else return base.PointToClient(p);
		}

		public new System.Drawing.Point PointToScreen(System.Drawing.Point p)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlPointToScreen),
					new object[] { this, new object[] {p}});
				return (System.Drawing.Point)this.EndInvoke(result);
			}
			else return base.PointToScreen(p);
		}

		public new virtual bool PreProcessMessage(ref Message msg)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlPreProcessMessage),
					new object[] { this, new object[] {msg}});
				return (bool)this.EndInvoke(result);
			}
			else return base.PreProcessMessage(ref msg);
		}

		public new Rectangle RectangleToClient(Rectangle r)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlRectangleToClient),
					new object[] { this, new object[] {r}});
				return (Rectangle)this.EndInvoke(result);
			}
			else return base.RectangleToClient(r);
		}

		public new Rectangle RectangleToScreen(Rectangle r)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlRectangleToScreen),
					new object[] { this, new object[] {r}});
				return (Rectangle)this.EndInvoke(result);
			}
			else return base.RectangleToScreen(r);
		}

		public new virtual void Refresh()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Refresh));
			else base.Refresh();
		}

		public new virtual void ResetBackColor()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetBackColor));
			else base.ResetBackColor();
		}

		public new void ResetBindings()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetBindings));
			else base.ResetBindings();
		}

		public new virtual void ResetCursor()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetCursor));
			else base.ResetCursor();
		}

		public new virtual void ResetFont()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetFont));
			else base.ResetFont();
		}

		public new virtual void ResetForeColor()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetForeColor));
			else base.ResetForeColor();
		}

		public new void ResetImeMode()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetImeMode));
			else base.ResetImeMode();
		}

		public new virtual void ResetRightToLeft()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetRightToLeft));
			else base.ResetRightToLeft();
		}

		public new virtual void ResetText()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResetText));
			else base.ResetText();
		}

		public new void ResumeLayout()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.ResumeLayout));
			else base.ResumeLayout();
		}

		public new void ResumeLayout(bool performLayout)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlResumeLayout),
					new object[] { this, new object[] {performLayout}});
			}
			else base.ResumeLayout(performLayout);
		}

		public new void Scale(SizeF ratio)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlScale),
					new object[] { this, new object[] {ratio}});
			}
			else base.Scale(ratio);
		}

		public new void ScrollControlIntoView(Control activeControl)
		{
			if(base.InvokeRequired)
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallScrollableControlScrollControlIntoView),
					new object[] { this, new object[] { activeControl }});
			else base.ScrollControlIntoView(activeControl);
		}

		public new void Select()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Select));
			else base.Select();
		}

		public new void Select(int start, int length)
		{
			if(base.InvokeRequired)
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallUpDownBaseSelect),
					new object[] { this, new object[] { start, length }});
			else base.Select(start, length);
		}

		public new bool SelectNextControl(Control ctl,
			bool forward, bool tabStopOnly,	bool nested, bool wrap)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallControlSelectNextControl),
					new object[] { this,
									 new object[] { ctl, forward, tabStopOnly, nested, wrap }});
				return (bool)this.EndInvoke(result);
			}
			else return base.SelectNextControl(ctl, forward, tabStopOnly, nested, wrap);
		}

		public new void SendToBack()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.SendToBack));
			else base.SendToBack();
		}

		public new void SetAutoScrollMargin(int x, int y)
		{
			if(base.InvokeRequired)
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallScrollableControlSetAutoScrollMargin),
					new object[] { this, new object[] { x, y }});
			else base.SetAutoScrollMargin(x, y);
		}

		public new void SetBounds(int x, int y, int width, int height)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlSetBounds),
					new object[] { this, new object[] { x, y, width, height }});
			}
			else base.SetBounds(x, y, width, height);
		}

		public new void SetBounds(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlSetBounds),
					new object[] { this, 
									 new object[] { x, y, width, height, specified }});
			}
			else base.SetBounds(x, y, width, height, specified);
		}

		public new void Show()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Show));
			else base.Show();
		}

		public new void SuspendLayout()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.SuspendLayout));
			else base.SuspendLayout();
		}

		public new virtual string ToString()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallObjectToString),
					new object[] { this, new object[] {}});
				return (string)this.EndInvoke(result);
			}
			else return base.ToString();
		}

		public override void UpButton()
		{
            if(base.InvokeRequired)
                this.Invoke(new MethodInvoker(base.UpButton));
            else base.UpButton();
        }

        public new void Update()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Update));
			else base.Update();
		}

		public new bool Validate()
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallContainerControlValidate),
					new object[] { this, new object[] { }});
				return (bool)this.EndInvoke(result);
			}
			else return base.Validate();
		}

		#endregion

		// VA2CST - modern controls - begin
		#region Modern look

		// The box is made of three windows: this control (border), the text box and the two arrows.
		// Each one shows its part of the same picture. With no style set (see ModernControls.cs),
		// nothing here is used and Windows draws the box as before.

		private const int WM_SETFOCUS = 0x0007;
		private const int WM_KILLFOCUS = 0x0008;
		private const int WM_ENABLE = 0x000A;
		private const int WM_SETTEXT = 0x000C;
		private const int WM_PAINT = 0x000F;
		private const int WM_ERASEBKGND = 0x0014;
		private const int WM_SETFONT = 0x0030;
		private const int WM_KEYDOWN = 0x0100;
		private const int WM_CHAR = 0x0102;
		private const int WM_TIMER = 0x0113;
		private const int WM_CTLCOLOREDIT = 0x0133;
		private const int WM_MOUSEMOVE = 0x0200;
		private const int WM_LBUTTONDOWN = 0x0201;
		private const int WM_LBUTTONDBLCLK = 0x0203;
		private const int WM_CUT = 0x0300;
		private const int WM_PASTE = 0x0302;
		private const int WM_CLEAR = 0x0303;
		private const int WM_UNDO = 0x0304;
		private const int WM_PRINTCLIENT = 0x0318;
		private const int EM_GETSEL = 0x00B0;
		private const int EM_SETSEL = 0x00B1;
		private const int EM_REPLACESEL = 0x00C2;
		private const int EM_POSFROMCHAR = 0x00D6;
		private const int DC_BRUSH = 18;

		[DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
		[DllImport("gdi32.dll")] private static extern int SetBkColor(IntPtr hdc, int color);
		[DllImport("gdi32.dll")] private static extern int SetTextColor(IntPtr hdc, int color);
		[DllImport("gdi32.dll")] private static extern int SetDCBrushColor(IntPtr hdc, int color);
		[DllImport("gdi32.dll")] private static extern IntPtr GetStockObject(int index);

		private Thetis.ModernStyle _modern = null;
		private ModernPart _modernEdit = null;
		private ModernPart _modernArrows = null;
		private Color _modernBack = Color.Black;	// skin colour behind the control

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Thetis.ModernStyle ModernStyle
		{
			get { return _modern; }
			set
			{
				_modern = value;

				if(_modern != null && _modernEdit == null)
				{
					foreach(Control c in base.Controls)
					{
						if(c is TextBoxBase) _modernEdit = new ModernPart(this, c);
						else if(_modernArrows == null) _modernArrows = new ModernPart(this, c);
					}
				}
				else if(_modern == null)
				{
					if(_modernEdit != null) _modernEdit.Detach();
					if(_modernArrows != null) _modernArrows.Detach();
					_modernEdit = _modernArrows = null;
				}
				base.Invalidate(true);
			}
		}

		protected override void WndProc(ref Message m)
		{
			if(_modern != null)
			{
				switch(m.Msg)
				{
					case WM_ERASEBKGND:
						m.Result = (IntPtr)1;
						return;
					case WM_PAINT:
						Thetis.ModernControls.PaintWindow(ref m, delegate(Graphics g) { drawModernPart(g, null); });
						return;
					case WM_PRINTCLIENT:
						using(Graphics g = Graphics.FromHdc(m.WParam)) drawModernPart(g, null);
						m.Result = IntPtr.Zero;
						return;
					case WM_CTLCOLOREDIT:
						// what Windows draws while typing, before our own drawing: same colours, no flash
						Color face = _modern.FaceColor(_modernBack);
						SetBkColor(m.WParam, ColorTranslator.ToWin32(face));
						SetTextColor(m.WParam, ColorTranslator.ToWin32(_modern.ReadableText(base.ForeColor, face)));
						SetDCBrushColor(m.WParam, ColorTranslator.ToWin32(face));
						m.Result = GetStockObject(DC_BRUSH);
						return;
				}
			}
			base.WndProc(ref m);
		}

		// part = null for the control itself
		private void drawModernPart(Graphics target, ModernPart part)
		{
			int w = base.Width, h = base.Height;
			if(w < 24 || h < 8) return;

			using(Bitmap bmp = new Bitmap(w, h, Drawing.Imaging.PixelFormat.Format32bppRgb))
			using(Graphics g = Graphics.FromImage(bmp))
			{
				// the corners show the real skin behind the control, picture included
				Control parent = base.Parent;
				if(parent != null)
				{
					g.TranslateTransform(-base.Left, -base.Top);
					using(PaintEventArgs pe = new PaintEventArgs(g, base.Bounds))
						InvokePaintBackground(parent, pe);
					g.ResetTransform();
					_modernBack = bmp.GetPixel(0, h / 2);
				}

				Color face = _modern.FaceColor(_modernBack);
				Color text = _modern.ReadableText(base.ForeColor, face);
				Color arrow = _modern.Arrow(_modernBack), pressed = Thetis.ModernStyle.Mix(arrow, text, 0.7f);
				if(!base.Enabled)
				{
					text = Thetis.ModernStyle.Mix(text, face, 0.6f);
					arrow = Thetis.ModernStyle.Mix(arrow, face, 0.6f);
				}

				// arrow under the mouse button
				int down = 0;
				if(_modernArrows != null && _modernArrows.Control.Capture && (MouseButtons & MouseButtons.Left) != 0)
					down = _modernArrows.Control.PointToClient(MousePosition).Y < _modernArrows.Control.Height / 2 ? 1 : 2;
				Color arrowUp = down == 1 ? pressed : arrow, arrowDown = down == 2 ? pressed : arrow;

				// a real colour (red for the TX attenuation) is a warning from Thetis: keep it
				Color tint = base.BackColor;
				float tinted = Math.Max(tint.R, Math.Max(tint.G, tint.B)) - Math.Min(tint.R, Math.Min(tint.G, tint.B)) > 40 ? 0.6f : 0;
				RectangleF inside = new RectangleF(2, 2, w - 4, h - 4);

				Thetis.ModernStyle.Paint(bmp, delegate(int x, int y, Color old)
				{
					Color c = _modern.FacePixel(x, y, w, h, _modernBack, old);
					if(tinted > 0)
						c = Thetis.ModernStyle.Mix(c, tint, tinted * Thetis.ModernStyle.Fill(Thetis.ModernStyle.RoundRectDistance(x, y, inside, 3)));
					if(y > 3 && y < h - 4)	// line between the number and the arrows
						c = Thetis.ModernStyle.Mix(c, text, 0.1f * Thetis.ModernStyle.Line(x + 0.5f - (w - 14), 1.5f));
					if(y < h / 2)
						return Thetis.ModernStyle.Mix(c, arrowUp, Thetis.ModernStyle.Line(Thetis.ModernStyle.ArrowDistance(x, h - 1 - y, w - 8.5f, h - 4.8f, 3), 1.5f));
					return Thetis.ModernStyle.Mix(c, arrowDown, Thetis.ModernStyle.Line(Thetis.ModernStyle.ArrowDistance(x, y, w - 8.5f, h - 4.8f, 3), 1.5f));
				});

				if(part != null && part == _modernEdit) drawModernText(g, text);

				Rectangle r = part == null ? new Rectangle(0, 0, w, h) : part.Control.Bounds;
				target.DrawImage(bmp, new Rectangle(0, 0, r.Width, r.Height), r, GraphicsUnit.Pixel);
			}
		}

		// the text goes exactly where Windows puts it, so the cursor and the mouse still match
		private void drawModernText(Graphics g, Color color)
		{
			Control edit = _modernEdit.Control;
			string s = edit.Text;
			if(s.Length == 0) return;

			const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
			Drawing.Point first = charPosition(edit, 0);
			TextRenderer.DrawText(g, s, edit.Font, new Drawing.Point(edit.Left + first.X, edit.Top + first.Y), color, flags);

			if(!edit.Focused) return;
			int sel = (int)SendMessage(edit.Handle, EM_GETSEL, IntPtr.Zero, IntPtr.Zero);
			int start = Math.Min(sel & 0xffff, s.Length), end = Math.Min((sel >> 16) & 0xffff, s.Length);
			if(end <= start) return;

			string selected = s.Substring(start, end - start);
			Drawing.Point p = charPosition(edit, start);
			Drawing.Size size = TextRenderer.MeasureText(g, selected, edit.Font, new Drawing.Size(int.MaxValue, int.MaxValue), flags);
			Rectangle box = new Rectangle(edit.Left + p.X, edit.Top + p.Y, size.Width, size.Height);
			using(Brush b = new SolidBrush(_modern.Selection(_modernBack))) g.FillRectangle(b, box);
			TextRenderer.DrawText(g, selected, edit.Font, box.Location, color, flags);
		}

		private static Drawing.Point charPosition(Control edit, int index)
		{
			int pos = (int)SendMessage(edit.Handle, EM_POSFROMCHAR, (IntPtr)index, IntPtr.Zero);
			return new Drawing.Point((short)(pos & 0xffff), (short)((pos >> 16) & 0xffff));
		}

		private class ModernPart : NativeWindow
		{
			private readonly NumericUpDownTS _owner;
			public readonly Control Control;

			public ModernPart(NumericUpDownTS owner, Control control)
			{
				_owner = owner;
				Control = control;
				control.HandleCreated += handleCreated;
				if(control.IsHandleCreated) AssignHandle(control.Handle);
			}

			public void Detach()
			{
				Control.HandleCreated -= handleCreated;
				ReleaseHandle();
			}

			private void handleCreated(object sender, EventArgs e)
			{
				ReleaseHandle();
				AssignHandle(Control.Handle);
			}

			protected override void WndProc(ref Message m)
			{
				switch(m.Msg)
				{
					case WM_ERASEBKGND:
						m.Result = (IntPtr)1;
						return;
					case WM_PAINT:
						Thetis.ModernControls.PaintWindow(ref m, delegate(Graphics g) { _owner.drawModernPart(g, this); });
						return;
					case WM_PRINTCLIENT:
						using(Graphics g = Graphics.FromHdc(m.WParam)) _owner.drawModernPart(g, this);
						m.Result = IntPtr.Zero;
						return;
				}

				base.WndProc(ref m);

				if(this != _owner._modernEdit) return;
				switch(m.Msg)	// Windows draws the text by itself after these messages: draw over it
				{
					case WM_MOUSEMOVE:
						if(((long)m.WParam & 1) != 0) redraw();	// selecting with the left button
						break;
					case WM_SETFOCUS: case WM_KILLFOCUS: case WM_ENABLE: case WM_SETTEXT: case WM_SETFONT:
					case WM_KEYDOWN: case WM_CHAR: case WM_TIMER: case WM_LBUTTONDOWN: case WM_LBUTTONDBLCLK:
					case WM_CUT: case WM_PASTE: case WM_CLEAR: case WM_UNDO: case EM_SETSEL: case EM_REPLACESEL:
						redraw();
						break;
				}
			}

			private void redraw()
			{
				if(!Control.IsHandleCreated) return;
				Control.Invalidate();
				Control.Update();
			}
		}

		#endregion
		// VA2CST - modern controls - end

		//MW0LGE_22b
		private bool _tinyStep = false;
		public bool TinyStep
        {
            get { return _tinyStep; }
            set { _tinyStep = value; }
        }
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			decimal newValue = this.Value;

			decimal step = this.Increment;

			if(this.DecimalPlaces > 0 && _tinyStep && step != (decimal)0.1f)
				step = (decimal)0.1f;

			if (e.Delta > 0)
				newValue += step;
			else
				newValue -= step;

			if (newValue > this.Maximum)
				newValue = this.Maximum;
			else
				if (newValue < this.Minimum)
				newValue = this.Minimum;

			this.Value = newValue;
		}
	}
}
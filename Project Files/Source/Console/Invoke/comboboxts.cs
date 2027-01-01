//=================================================================
// comboboxts.cs
//=================================================================
// This file implements a thread-safe ComboBox control based on the
// System.Windows.Forms.ComboBox class.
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
	public class ComboBoxTS : ComboBox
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

		public new Color BackColor
		{
			get { return base.BackColor; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxBackColor), new object[] {this, value});
				else base.BackColor = value;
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

		public new object DataSource
		{
			get { return base.DataSource; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetListControlDataSource), new object[] {this, value});
				else base.DataSource = value;
			}
		}

		public new string DisplayMember
		{
			get { return base.DisplayMember; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetListControlDisplayMember), new object[] {this, value});
				else base.DisplayMember = value;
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

		public new DrawMode DrawMode
		{
			get { return base.DrawMode; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxDrawMode), new object[] {this, value});
				else base.DrawMode = value;
			}
		}

		public new ComboBoxStyle DropDownStyle
		{
			get { return base.DropDownStyle; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxDropDownStyle), new object[] {this, value});
				else base.DropDownStyle = value;
			}
		}

		public new int DropDownWidth
		{
			get { return base.DropDownWidth; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxDropDownWidth), new object[] {this, value});
				else base.DropDownWidth = value;
			}
		}

		public new bool DroppedDown
		{
			get { return base.DroppedDown; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxDroppedDown), new object[] {this, value});
				else base.DroppedDown = value;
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
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxForeColor), new object[] {this, value});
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

		public new bool IntegralHeight
		{
			get { return base.IntegralHeight; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxIntegralHeight), new object[] {this, value});
				else base.IntegralHeight = value;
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

		public new int MaxDropDownItems
		{
			get { return base.MaxDropDownItems; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxMaxDropDownItems), new object[] {this, value});
				else base.MaxDropDownItems = value;
			}
		}

		public new int MaxLength
		{
			get { return base.MaxLength; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxMaxLength), new object[] {this, value});
				else base.MaxLength = value;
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

		public new int SelectedIndex
		{
			get { return base.SelectedIndex; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxSelectedIndex), new object[] {this, value});
				else base.SelectedIndex = value;
			}
		}

		public new object SelectedItem
		{
			get { return base.SelectedItem; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxSelectedItem), new object[] {this, value});
				else base.SelectedItem = value;
			}
		}

		public new virtual string SelectedText
		{
			get { return base.SelectedText; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxSelectedText), new object[] {this, value});
				else base.SelectedText = value;
			}
		}

		public new object SelectedValue
		{
			get { return base.SelectedValue; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetListControlSelectedValue), new object[] {this, value});
				else base.SelectedValue = value;
			}
		}
      
		public new int SelectionLength
		{
			get { return base.SelectionLength; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxSelectionLength), new object[] {this, value});
				else base.SelectionLength = value;
			}
		}

		public new int SelectionStart
		{
			get { return base.SelectionStart; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxSelectionStart), new object[] {this, value});
				else base.SelectionStart = value;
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

		public new bool Sorted
		{
			get { return base.Sorted; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxSorted), new object[] {this, value});
				else base.Sorted = value;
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
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxText), new object[] {this, value});
				else base.Text = value;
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

		public new string ValueMember
		{
			get { return base.ValueMember; }
			set
			{
				if(base.InvokeRequired)
					this.Invoke(new UI.SetCtrlDel(UI.SetComboBoxValueMember), new object[] {this, value});
				else base.ValueMember = value;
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

		public new void BeginUpdate()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.BeginUpdate));
			else base.BeginUpdate();
		}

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

		public new void EndUpdate()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.EndUpdate));
			else base.EndUpdate();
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

		public new int FindString(string s)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallComboBoxFindString),
					new object[] { this, new object[] { s }});
				return (int)this.EndInvoke(result);
			}
			else return base.FindString(s);
		}

		public new int FindString(string s,	int startIndex)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallComboBoxFindString),
					new object[] { this, new object[] { s, startIndex }});
				return (int)this.EndInvoke(result);
			}
			else return base.FindString(s, startIndex);
		}

		public new int FindStringExact(string s)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallComboBoxFindStringExact),
					new object[] { this, new object[] { s }});
				return (int)this.EndInvoke(result);
			}
			else return base.FindStringExact(s);
		}

		public new int FindStringExact(string s,	int startIndex)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallComboBoxFindStringExact),
					new object[] { this, new object[] { s, startIndex }});
				return (int)this.EndInvoke(result);
			}
			else return base.FindStringExact(s, startIndex);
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

		public new int GetItemHeight(int index)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallComboBoxGetItemHeight),
					new object[] { this, new object[] { index }});
				return (int)this.EndInvoke(result);
			}
			else return base.GetItemHeight(index);
		}

		public new string GetItemText(object item)
		{
			if(base.InvokeRequired)
			{
				IAsyncResult result = this.BeginInvoke(
					new UI.CtrlRetFunc(UI.CallListControlGetItemText),
					new object[] { this, new object[] { item }});
				return (string)this.EndInvoke(result);
			}
			else return base.GetItemText(item);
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
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallControlInvalidate),
					new object[] { this, new object[] { region, invalidateChildren }});
			}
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

		public new void Select(int start, int length)
		{
			if(base.InvokeRequired)
			{
				this.Invoke(
					new UI.CtrlVoidFunc(UI.CallTextBoxBaseSelect),
					new object[] { this, new object[] { start, length }});
			}
			else base.Select(start, length);
		}

		public new void Select()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Select));
			else base.Select();
		}

		public new void SelectAll()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.SelectAll));
			else base.SelectAll();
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

		public new void Update()
		{
			if(base.InvokeRequired)
				this.Invoke(new MethodInvoker(base.Update));
			else base.Update();
		}

		#endregion

		// VA2CST - modern controls - begin
		#region Modern look

		// The list is drawn here only when a style is set (see ModernControls.cs).
		// With no style, every override below goes straight to the original code.

		private const int MODERN_ITEM_HEIGHT = 17;
		private const int WM_PAINT = 0x000F;
		private const int WM_ERASEBKGND = 0x0014;
		private const int WM_NCPAINT = 0x0085;
		private const int WM_PRINT = 0x0317;
		private const int WM_PRINTCLIENT = 0x0318;
		private const int CB_SETITEMHEIGHT = 0x0153;

		[StructLayout(LayoutKind.Sequential)]
		private struct RECT { public int left, top, right, bottom; }

		[StructLayout(LayoutKind.Sequential)]
		private struct PAINTSTRUCT
		{
			public IntPtr hdc;
			public int fErase;
			public RECT rcPaint;
			public int fRestore;
			public int fIncUpdate;
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct COMBOBOXINFO
		{
			public int cbSize;
			public RECT rcItem;
			public RECT rcButton;
			public int stateButton;
			public IntPtr hwndCombo;
			public IntPtr hwndItem;
			public IntPtr hwndList;
		}

		[DllImport("user32.dll")] private static extern IntPtr BeginPaint(IntPtr hWnd, ref PAINTSTRUCT ps);
		[DllImport("user32.dll")] private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT ps);
		[DllImport("user32.dll")] private static extern bool GetComboBoxInfo(IntPtr hWnd, ref COMBOBOXINFO info);
		[DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
		[DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr hWnd);
		[DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);
		[DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] private static extern int SetWindowTheme(IntPtr hWnd, string app, string idList);

		private Thetis.ModernStyle _modern = null;
		private DrawMode _classicDrawMode;
		private int _classicDropDownHeight;
		private bool _classicIntegralHeight;
		private bool _modernHot = false;
		private bool _modernOpen = false;
		private int _modernChosen = -1;			// chosen item while the list is open; SelectedIndex follows the mouse
		private Color _modernBack = Color.Black;	// skin colour behind the control
		private ModernListWindow _modernList = null;

		[Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Thetis.ModernStyle ModernStyle
		{
			get { return _modern; }
			set
			{
				if(value != null && base.DropDownStyle != ComboBoxStyle.DropDownList) return;	// not for editable lists

				bool was = _modern != null;
				_modern = value;

				if(value != null && !was)
				{
					_classicDrawMode = base.DrawMode;
					_classicDropDownHeight = base.DropDownHeight;
					_classicIntegralHeight = base.IntegralHeight;
					base.IntegralHeight = false;
					base.DrawMode = DrawMode.OwnerDrawFixed;
				}
				else if(value == null && was)
				{
					releaseModernList();
					base.DrawMode = _classicDrawMode;
					base.DropDownHeight = _classicDropDownHeight;
					base.IntegralHeight = _classicIntegralHeight;
				}

				if(value != null) attachModernList();
				base.Invalidate();
			}
		}

		private void attachModernList()
		{
			if(_modern == null || !base.IsHandleCreated) return;

			// taller lines in the open list only, the closed control keeps its height
			SendMessage(base.Handle, CB_SETITEMHEIGHT, IntPtr.Zero, (IntPtr)MODERN_ITEM_HEIGHT);

			COMBOBOXINFO info = new COMBOBOXINFO();
			info.cbSize = Marshal.SizeOf(typeof(COMBOBOXINFO));
			if(!GetComboBoxInfo(base.Handle, ref info) || info.hwndList == IntPtr.Zero) return;

			if(_modernList == null || _modernList.Handle != info.hwndList)
			{
				releaseModernList();
				_modernList = new ModernListWindow(this);
				_modernList.AssignHandle(info.hwndList);
			}
		}

		private void releaseModernList()
		{
			if(_modernList == null) return;
			_modernList.ReleaseHandle();
			_modernList = null;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			attachModernList();
		}

		protected override void OnHandleDestroyed(EventArgs e)
		{
			releaseModernList();
			base.OnHandleDestroyed(e);
		}

		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			attachModernList();
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			_modernHot = true;
			if(_modern != null) base.Invalidate();
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			_modernHot = false;
			if(_modern != null) base.Invalidate();
		}

		protected override void OnDropDown(EventArgs e)
		{
			base.OnDropDown(e);
			if(_modern == null) return;

			_modernChosen = base.SelectedIndex;
			_modernOpen = true;
			int lines = Math.Min(Math.Max(base.Items.Count, 1), base.MaxDropDownItems);
			base.DropDownHeight = lines * MODERN_ITEM_HEIGHT + 2;
			if(_modernList != null)	// dark or normal scroll bar
				SetWindowTheme(_modernList.Handle, _modernBack.GetBrightness() < 0.5f ? "DarkMode_Explorer" : null, null);
		}

		protected override void OnDropDownClosed(EventArgs e)
		{
			_modernOpen = false;
			base.OnDropDownClosed(e);
			if(_modern != null) base.Invalidate();
		}

		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			if(_modern != null)
			{
				_modernChosen = base.SelectedIndex;
				base.Invalidate();
			}
			base.OnSelectedIndexChanged(e);
		}

		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			if(_modern == null)
			{
				base.OnDrawItem(e);
				return;
			}

			if((e.State & DrawItemState.ComboBoxEdit) != 0)	// Windows refreshes the closed control
				drawModernFace(e.Graphics);
			else if(e.Index >= 0 && e.Index < base.Items.Count && e.Bounds.Width > 0 && e.Bounds.Height > 0)
				drawModernItem(e);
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
						PAINTSTRUCT ps = new PAINTSTRUCT();
						IntPtr hdc = BeginPaint(m.HWnd, ref ps);
						try
						{
							if(hdc != IntPtr.Zero)
								using(Graphics g = Graphics.FromHdc(hdc)) drawModernFace(g);
						}
						finally { EndPaint(m.HWnd, ref ps); }
						m.Result = IntPtr.Zero;
						return;
					case WM_PRINTCLIENT:
						using(Graphics g = Graphics.FromHdc(m.WParam)) drawModernFace(g);
						m.Result = IntPtr.Zero;
						return;
				}
			}
			base.WndProc(ref m);
		}

		private void drawModernFace(Graphics target)
		{
			int w = base.ClientSize.Width, h = base.ClientSize.Height;
			if(w < 4 || h < 4) return;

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

				bool enabled = base.Enabled;
				Color top = _modern.FaceTop(_modernBack), bottom = _modern.FaceBottom(_modernBack);
				Color border = _modern.Border(_modernBack), arrow = _modern.Arrow(_modernBack);
				Color text = _modern.ReadableText(base.ForeColor, bottom);
				if(!enabled)
				{
					text = Thetis.ModernStyle.Mix(text, bottom, 0.6f);
					arrow = Thetis.ModernStyle.Mix(arrow, bottom, 0.6f);
				}
				else if(_modernHot || _modernOpen)
				{
					top = Thetis.ModernStyle.Mix(top, text, 0.06f);
					bottom = Thetis.ModernStyle.Mix(bottom, text, 0.06f);
					border = Thetis.ModernStyle.Mix(border, arrow, 0.3f);
				}

				g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
				using(Drawing.Drawing2D.GraphicsPath path = Thetis.ModernStyle.RoundRect(new RectangleF(0.5f, 0.5f, w - 2, h - 2), _modern.Radius))
				using(Brush face = new Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0, -1, w, h + 2), top, bottom, 90f))
				using(Pen pen = new Pen(border))
				{
					g.FillPath(face, path);
					g.DrawPath(pen, path);
				}

				float x = w - 10.5f, y = h / 2f - 2f;
				using(Pen pen = new Pen(arrow, 1.4f))
					g.DrawLines(pen, new PointF[] { new PointF(x - 3.5f, y), new PointF(x, y + 3.5f), new PointF(x + 3.5f, y) });

				int index = _modernOpen ? _modernChosen : base.SelectedIndex;
				if(index >= 0 && index < base.Items.Count)
					TextRenderer.DrawText(g, base.GetItemText(base.Items[index]), base.Font, new Rectangle(4, 0, w - 20, h), text,
						TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

				target.DrawImageUnscaled(bmp, 0, 0);
			}
		}

		private void drawModernItem(DrawItemEventArgs e)
		{
			int w = e.Bounds.Width, h = e.Bounds.Height;
			bool chosen = e.Index == _modernChosen;
			bool hover = (e.State & DrawItemState.Selected) != 0;

			using(Bitmap bmp = new Bitmap(w, h, Drawing.Imaging.PixelFormat.Format32bppRgb))
			using(Graphics g = Graphics.FromImage(bmp))
			{
				Color back = _modern.ListBack(_modernBack);
				g.Clear(back);

				if(chosen || hover)
				{
					back = chosen ? _modern.ListActive(_modernBack) : _modern.ListHover(_modernBack);
					if(chosen && hover) back = Thetis.ModernStyle.Mix(back, _modern.Text(_modernBack), 0.08f);
					g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
					using(Drawing.Drawing2D.GraphicsPath path = Thetis.ModernStyle.RoundRect(new RectangleF(1.5f, 0, w - 4, h - 1), 3))
					using(Brush brush = new SolidBrush(back))
						g.FillPath(brush, path);
					g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.None;
					if(chosen)
						using(Brush brush = new SolidBrush(_modern.Arrow(_modernBack)))
							g.FillRectangle(brush, 2, 3, 2, h - 7);
				}

				TextRenderer.DrawText(g, base.GetItemText(base.Items[e.Index]), base.Font, new Rectangle(7, 0, w - 8, h), _modern.Text(_modernBack),
					TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

				e.Graphics.DrawImageUnscaled(bmp, e.Bounds.X, e.Bounds.Y);
			}
		}

		// border of the open list, normally drawn by Windows
		private class ModernListWindow : NativeWindow
		{
			private readonly ComboBoxTS _owner;
			public ModernListWindow(ComboBoxTS owner) { _owner = owner; }

			protected override void WndProc(ref Message m)
			{
				base.WndProc(ref m);
				if(m.Msg == WM_NCPAINT)
				{
					IntPtr hdc = GetWindowDC(m.HWnd);
					if(hdc == IntPtr.Zero) return;
					try { drawBorder(m.HWnd, hdc); }
					finally { ReleaseDC(m.HWnd, hdc); }
				}
				else if(m.Msg == WM_PRINT && ((long)m.LParam & 2) != 0)	// PRF_NONCLIENT, used by the opening animation
					drawBorder(m.HWnd, m.WParam);
			}

			private void drawBorder(IntPtr hWnd, IntPtr hdc)
			{
				RECT r;
				if(_owner._modern == null || !GetWindowRect(hWnd, out r)) return;
				using(Graphics g = Graphics.FromHdc(hdc))
				using(Pen pen = new Pen(_owner._modern.ListBorder(_owner._modernBack)))
					g.DrawRectangle(pen, 0, 0, r.right - r.left - 1, r.bottom - r.top - 1);
			}
		}

		#endregion
		// VA2CST - modern controls - end
	}
}
using BLL.Abstraction;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement_core;

internal class WindowsNotificationSender : ISmsSender,IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    public WindowsNotificationSender()
    {
        _notifyIcon = new NotifyIcon()
        {
            Icon=SystemIcons.Information,
            Text="HotelManagement",
            Visible=true
        };
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }

    public Task<OperationResult> SendAsync(string mobileNumber, string message)
    {
        if (string.IsNullOrWhiteSpace(mobileNumber))
        {
            return Task.FromResult(OperationResult.Failed("شماره موبایل موجود نمی باشد"));
        }
        if (string.IsNullOrWhiteSpace(message))
        {
            return Task.FromResult(OperationResult.Failed("پیامی برای ارسال وجود ندارد"));
        }
        _notifyIcon.ShowBalloonTip(150000,"کد تایید هتل",$"{message} : {mobileNumber} کد تایید برای",ToolTipIcon.Info);
        return Task.FromResult(OperationResult.Ok());
    }
}

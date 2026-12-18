#region Copyright (C) 2005-2008 Team MediaPortal

/* 
 *	Copyright (C) 2005-2008 Team MediaPortal
 *	http://www.team-mediaportal.com
 *
 *  This Program is free software; you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation; either version 2, or (at your option)
 *  any later version.
 *   
 *  This Program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 *  GNU General Public License for more details.
 *   
 *  You should have received a copy of the GNU General Public License
 *  along with GNU Make; see the file COPYING.  If not, write to
 *  the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA. 
 *  http://www.gnu.org/copyleft/gpl.html
 *
 */

#endregion

using System;
using System.IO;
using System.Collections;
using System.Xml.Serialization;

using MediaPortal.Database;
using MediaPortal.Dialogs;
using MediaPortal.GUI.View;
using MediaPortal.Util;
using MediaPortal.GUI.Library;
using MediaPortal.Configuration;
using Common.GUIPlugins;
using Layout = MediaPortal.GUI.Library.GUIFacadeControl.Layout;


namespace MediaPortal.GUI.GUIPrograms
{
  /// <summary>
  /// The GUIPrograms plugin is used to list a collection of arbitrary files
  /// and use them as arguments when launching external applications.
  /// </summary>
  /// 
  public class GUIPrograms : WindowPluginBase
  {
    bool destroying = false;
    #region enums

    #endregion

    #region Serialisation

    [Serializable]
    public class MapSettings
    {
      protected int _SortBy;
      protected int _ViewAs;
      protected bool _SortAscending;
      protected int _LastAppID;
      protected int _LastFileID;
      protected int _LastViewLevel;
      protected bool _OverviewVisible;

      public MapSettings()
      {
        _SortBy = 0; //name
        _ViewAs = 0; //list
        _SortAscending = true;
        _OverviewVisible = true;
        _LastAppID = - 1;
        _LastFileID = - 1;
        _LastViewLevel = 0;
      }


      [XmlElement("SortBy")]
      public int SortBy
      {
        get { return _SortBy; }
        set { _SortBy = value; }
      }

      [XmlElement("ViewAs")]
      public int ViewAs
      {
        get { return _ViewAs; }
        set { _ViewAs = value; }
      }

      [XmlElement("SortAscending")]
      public bool SortAscending
      {
        get { return _SortAscending; }
        set { _SortAscending = value; }
      }

      [XmlElement("OverviewVisible")]
      public bool OverviewVisible
      {
        get { return _OverviewVisible; }
        set { _OverviewVisible = value; }
      }

      [XmlElement("LastAppID")]
      public int LastAppID
      {
        get { return _LastAppID; }
        set { _LastAppID = value; }
      }

      [XmlElement("LastFileID")]
      public int LastFileID
      {
        get { return _LastFileID; }
        set { _LastFileID = value; }
      }

      [XmlElement("LastViewLevelID")]
      public int LastViewLevel
      {
        get { return _LastViewLevel; }
        set { _LastViewLevel = value; }
      }
    }

    

    

    void LoadLastAppIDFromSettings()
    {
      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
      {
        mapSettings.LastAppID = xmlreader.GetValueAsInt("myprograms", "lastAppID", - 1);
        mapSettings.LastViewLevel = xmlreader.GetValueAsInt("myprograms", "lastViewLevel", - 1);
        mapSettings.SortBy = xmlreader.GetValueAsInt("myprograms", "sortby", 0);
        mapSettings.SortAscending = xmlreader.GetValueAsBool("myprograms", "sortasc", true);
        mapSettings.OverviewVisible = xmlreader.GetValueAsBool("myprograms", "overviewvisible", true);
      }
    }

    void LoadFolderSettings(string directoryName)
    {
      if (directoryName == "")
        directoryName = "root";
      object o;
      FolderSettings.GetFolderSetting(directoryName, "Programs", typeof (MapSettings), out o);
      if (o != null)
        mapSettings = o as MapSettings;
      if (mapSettings == null)
        mapSettings = new MapSettings();
    }

    void SaveFolderSettings(string directoryName)
    {
      if (directoryName == "")
        directoryName = "root";
      FolderSettings.AddFolderSetting(directoryName, "Programs", typeof (MapSettings), mapSettings);
    }

    #endregion 

    #region SkinControls

    // Buttons
    [SkinControl(4)] protected GUIButtonControl btnRefresh = null;

    // Images                     
    [SkinControl(6)] protected GUIImage screenShotImage = null;

    #endregion 

    #region Constructor / Destructor

    public GUIPrograms()
    {
      GetID = (int) Window.WINDOW_FILES;
      apps = ProgramDatabase.AppList;
      LoadSettings();
      skipInit = true;
    }

    ~GUIPrograms()
    {
      SaveSettings();
      //FolderSettings.DeleteFolderSetting("root", "Programs");
    }

    #endregion 

    #region Init / DeInit

    void DeInitMyPrograms()
    {
      SaveSettings();
      // make sure the selected index wasn't reseted already
      // and save the index only if it's non-zero
      // otherwise: DXDevice.Reset clears selection 
      int itemIndex = GetSelectedItemNo();
      if (itemIndex > 0)
      {
        selectedItemIndex = GetSelectedItemNo();
      }
    }

    void InitMyPrograms()
    {
      LoadFolderSettings("");
      if (skipInit)
      {
        mapSettings.LastAppID = -1;
      }
      else
      {
        LoadLastAppIDFromSettings(); // hacky load back the last app id, otherwise this can get lost from dx resets....
      }
      lastApp = apps.GetAppByID(mapSettings.LastAppID);
      if (lastApp != null)
      {
        lastFilepath = lastApp.DefaultFilepath();
        lastApp.CurrentSortIndex = mapSettings.SortBy;
        lastApp.CurrentSortIsAscending = mapSettings.SortAscending;
        ViewHandler.CurrentLevel = mapSettings.LastViewLevel;
      }
      else
      {
        lastFilepath = "";
      }
      UpdateListControl();
      SwitchLayout();
      skipInit = false;
      if (selectedItemIndex >= 0)
      {
        GUIControl.SelectItemControl(GetID, facadeLayout.GetID, selectedItemIndex);
      }
    }

    #endregion 

    #region Base & Content Variables

    static Applist apps = ProgramDatabase.AppList;
    MapSettings mapSettings = new MapSettings();
    DirectoryHistory itemHistory = new DirectoryHistory();
    AppItem lastApp = null;
    string lastFilepath = "";
    int selectedItemIndex = - 1;
    int slideSpeed = 3000; // speed in milliseconds between two slides
    long slideTime = 0;
    bool skipInit = false;

    Layout[,] layouts;
    bool[,] sortasc;
    ProgramSort.SortMethod[,] sortby;

    static string _thumbnailPath = string.Empty;
    static string _lastThumbnailPath = string.Empty;

    #endregion 

    #region Properties / Helper Routines

    public static string ThumbnailPath
    {
      get
      {
        return _thumbnailPath;
      }
      set
      {
        if (value == "")
          _thumbnailPath = "";
        else if (File.Exists(value))
          _thumbnailPath = value;
      }
    }

    GUIListItem GetSelectedItem()
    {
      return facadeLayout.SelectedListItem;
    }

    int GetSelectedItemNo()
    {
      return facadeLayout.SelectedListItemIndex;
    }

    int GetCurrentFatherID()
    {
      if (lastApp != null)
      {
        return lastApp.AppID;
      }
      else
      {
        return - 1; // root
      }
    }

    ProgramViewHandler ViewHandler
    {
      get { return ProgramSettings.viewHandler; }
    }

    protected override GUIFacadeControl.Layout CurrentLayout
    {
      get
      {
        if (ViewHandler.View == null)
          return Layout.List;

        if (layouts == null)
        {
          layouts = new Layout[ViewHandler.Views.Count, 50];

          for (int i = 0; i < ViewHandler.Views.Count; ++i)
          {
            for (int j = 0; j < ViewHandler.Views[i].Filters.Count; ++j)
            {
              FilterDefinition def = (FilterDefinition)ViewHandler.Views[i].Filters[j];
              layouts[i, j] = GetLayoutNumber(def.DefaultView);
            }
          }
        }

        return layouts[ViewHandler.Views.IndexOf(ViewHandler.View), ViewHandler.CurrentLevel];
      }
      set
      {
        layouts[ViewHandler.Views.IndexOf(ViewHandler.View), ViewHandler.CurrentLevel] = value;
      }
    }

   protected override bool CurrentSortAsc
    {
      get
      {
        if (ViewHandler.View == null)
          return true;

        if (sortasc == null)
        {
          sortasc = new bool[ViewHandler.Views.Count, 50];

          for (int i = 0; i < ViewHandler.Views.Count; ++i)
          {
            for (int j = 0; j < ViewHandler.Views[i].Filters.Count; ++j)
            {
              FilterDefinition def = (FilterDefinition)ViewHandler.Views[i].Filters[j];
              sortasc[i, j] = def.SortAscending;
            }
          }
        }

        return sortasc[ViewHandler.Views.IndexOf(ViewHandler.View), ViewHandler.CurrentLevel];
      }
      set
      {
        sortasc[ViewHandler.Views.IndexOf(ViewHandler.View), ViewHandler.CurrentLevel] = value;
      }
    }

   ProgramSort.SortMethod CurrentSortMethod
    {
      get
      {
        if (ViewHandler.View == null)
          return ProgramSort.SortMethod.Name;

        if (sortby == null)
        {
          sortby = new ProgramSort.SortMethod[ViewHandler.Views.Count, 50];

          ArrayList sortStrings = new ArrayList();
          sortStrings.Add("Name");
          sortStrings.Add("Title");
          sortStrings.Add("Filename");
          sortStrings.Add("Rating");
          sortStrings.Add("LaunchCount");
          sortStrings.Add("LastTimeLaunched");

          for (int i = 0; i < ViewHandler.Views.Count; ++i)
          {
            for (int j = 0; j < ViewHandler.Views[i].Filters.Count; ++j)
            {
              FilterDefinition def = (FilterDefinition)ViewHandler.Views[i].Filters[j];
              int defaultSort = sortStrings.IndexOf(def.DefaultSort);

              if (defaultSort != -1)
                sortby[i, j] = (ProgramSort.SortMethod)defaultSort;
              else
                sortby[i, j] = ProgramSort.SortMethod.Name;
            }
          }
        }

        return sortby[ViewHandler.Views.IndexOf(ViewHandler.View), ViewHandler.CurrentLevel];
      }
      set
      {
        sortby[ViewHandler.Views.IndexOf(ViewHandler.View), ViewHandler.CurrentLevel] = value;
      }
    }

    #endregion 

    #region Overrides

    protected override string SerializeName
    {
      get
      {
        return "myprograms";
      }
    }

    protected override void SaveSettings()
    {
      base.SaveSettings();
      using (MediaPortal.Profile.Settings xmlwriter = new MediaPortal.Profile.MPSettings())
      {
        xmlwriter.SetValue(SerializeName, "lastAppID", mapSettings.LastAppID.ToString());
        //        xmlwriter.SetValue("myprograms", "lastViewLevel", mapSettings.LastViewLevel.ToString());
        xmlwriter.SetValue(SerializeName, "lastViewLevel", ViewHandler.CurrentLevel);
        xmlwriter.SetValue(SerializeName, "sortby", mapSettings.SortBy);
        xmlwriter.SetValueAsBool(SerializeName, "overviewvisible", mapSettings.OverviewVisible);
        xmlwriter.SetValue(SerializeName, "startWindow", ProgramState.StartWindow.ToString());
        xmlwriter.SetValue(SerializeName, "startview", ProgramState.View);
      }
    }

    protected override void  LoadSettings()
    {
      base.LoadSettings();
      string _slideSpeed = ProgramSettings.ReadSetting(ProgramUtils.cSLIDESPEED);
      if ((_slideSpeed != "") && (_slideSpeed != null))
      {
        slideSpeed = int.Parse(_slideSpeed);
      }

      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.MPSettings())
      {
        mapSettings.LastAppID = xmlreader.GetValueAsInt("myprograms", "lastAppID", -1);
        mapSettings.LastViewLevel = xmlreader.GetValueAsInt("myprograms", "lastViewLevel", -1);
        mapSettings.SortBy = xmlreader.GetValueAsInt("myprograms", "sortby", 0);
        mapSettings.SortAscending = xmlreader.GetValueAsBool("myprograms", "sortasc", true);
        mapSettings.OverviewVisible = xmlreader.GetValueAsBool("myprograms", "overviewvisible", true);

        ProgramState.StartWindow = xmlreader.GetValueAsInt("myprograms", "startWindow", GetID);
        ProgramState.View = xmlreader.GetValueAsString("myprograms", "startview", string.Empty);
      }
    }

    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + @"\myprograms.xml");
    }

    protected override bool AllowLayout(Layout layout)
    {
      if (layout == Layout.Playlist)
      {
        return false;
      }
      return true;
    }

    protected override void OnPageLoad()
    {
      if (handler == null)
      {
        handler = ViewHandler;
      }
      base.OnPageLoad();
      destroying = false;

      string view = ProgramState.View;
      if (view == string.Empty)
        view = ((ViewDefinition)ViewHandler.Views[0]).Name;
      ViewHandler.CurrentView = view;

      InitMyPrograms();
      UpdateButtonStates();
      RefreshThumbnail();

    }

    protected override void OnPageDestroy(int newWindowId)
    {
      DeInitMyPrograms();
      destroying = true;
      base.OnPageDestroy(newWindowId);
    }
    
    public override void Render(float timePassed)
    {
      base.Render(timePassed);

      if (ThumbnailPath != _lastThumbnailPath)
      {
        screenShotImage.FileName = ThumbnailPath;
        facadeLayout.FilmstripLayout.InfoImageFileName = ThumbnailPath;
        facadeLayout.FilmstripLayout.NeedRefresh();

        _lastThumbnailPath = ThumbnailPath;
      }

      if (destroying)
        _lastThumbnailPath = string.Empty;

      RenderThumbnail(timePassed);
   }

    void ScrapeFileInfo(FileItem curFile)
    {
      int minRelevance = 30;
      bool bSuccess = false;
      ScraperSaveType saveType = ScraperSaveType.DataAndImages;
      GUIDialogOK dlgOk = (GUIDialogOK)GUIWindowManager.GetWindow((int)Window.WINDOW_DIALOG_OK);
      GUIDialogProgress dlgProgress = (GUIDialogProgress)GUIWindowManager.GetWindow((int)Window.WINDOW_DIALOG_PROGRESS);
      dlgProgress.Reset();
      dlgProgress.ShowWaitCursor = false;
      dlgProgress.ShowProgressBar(false);
      dlgProgress.SetHeading("Lookup Gameinfo");
      dlgProgress.SetLine(1, curFile.Title);
      dlgProgress.SetLine(2, curFile.System_);
      dlgProgress.SetLine(3, "");
      dlgProgress.StartModal(GetID);
//      dlgProgress.SetPercentage(60);
      dlgProgress.Progress();
      bSuccess = curFile.FindFileInfo(myProgScraperType.ALLGAME);
      if ((bSuccess && curFile.FileInfoList.Count > 0) && ((FileInfo)(curFile.FileInfoList[0])).RelevanceNorm >= minRelevance)
      {
        GUIDialogSelect pDlg = (GUIDialogSelect)GUIWindowManager.GetWindow((int)Window.WINDOW_DIALOG_SELECT);
        if (null != pDlg)
        {
          pDlg.Reset();
          pDlg.SetHeading("Select Title");
          foreach (FileInfo item in curFile.FileInfoList)
          {
            if (item.RelevanceNorm >= minRelevance)
            {
              pDlg.Add(String.Format("{0} ({1})", item.Title, item.Platform));
            }
          }
          pDlg.DoModal(GetID);

          // and wait till user selects one
          int iSelectedGame = pDlg.SelectedLabel;
          if (iSelectedGame < 0) return;

          dlgProgress.StartModal(GetID);
          dlgProgress.Progress();
          dlgProgress.ShowProgressBar(false);
          curFile.FileInfoFavourite = (FileInfo)curFile.FileInfoList[iSelectedGame];

          curFile.FindFileInfoDetail(lastApp, curFile.FileInfoFavourite, myProgScraperType.ALLGAME, saveType);
          if ((saveType == ScraperSaveType.DataAndImages) || (saveType == ScraperSaveType.Data))
          {
//            dlgProgress.SetPercentage(60);
            dlgProgress.Progress();
            curFile.SaveFromFileInfoFavourite();
          }
//          dlgProgress.SetPercentage(100);
          dlgProgress.Progress();
          dlgProgress.Close();
          dlgProgress=null;
        }
        OnInfo(GetSelectedItemNo());
      }
      else
      {
        string strMsg = "";
        if (!bSuccess)
        {
          strMsg = "Connection failed";
          Log.Info("myPrograms: RefreshData failed");
        }
        else
        {
          strMsg = String.Format("No match for '{0}'", curFile.Title);
          Log.Info("myPrograms: No data found for '{0}'", curFile.Title);
        }
        if (null != dlgOk)
        {
          dlgOk.SetHeading(187);
          dlgOk.SetLine(1, strMsg);
          dlgOk.SetLine(2, string.Empty);
          dlgOk.DoModal(GetID);
        }
      }
    }

    protected void OnShowViews()
    {
      GUIDialogMenu dlg = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      if (dlg == null)
        return;
      dlg.Reset();
      dlg.SetHeading(499); // Actions
      dlg.Add(GUILocalizeStrings.Get(100000 + GetID)); // Files
      foreach (ViewDefinition view in ViewHandler.Views)
      {
        dlg.Add(view.LocalizedName);
      }
      dlg.DoModal(GetID);

      ApplyView(dlg.SelectedLabel);
    }

    protected override void SetView(int selectedViewId)
    {
      ApplyView(selectedViewId);
    }

    void ApplyView(int selectedLabel)
    {
      if (selectedLabel == -1)
        return;

      if (selectedLabel == 0)
      {
        int nNewWindow = (int) Window.WINDOW_FILES;
        ProgramState.StartWindow = nNewWindow;
        ProgramState.View = "";
        ViewHandler.CurrentView = null;
        if (nNewWindow != GetID)
        {
          GUIWindowManager.ReplaceWindow(nNewWindow);
        }
      }
      else
      {
        if (selectedLabel - 1 >= ViewHandler.Views.Count)
          return;
        ViewDefinition selectedView = ViewHandler.Views[selectedLabel - 1];
        ProgramState.View = selectedView.Name;
        ViewHandler.CurrentView = selectedView.Name;
        int nNewWindow = (int)GUIWindow.Window.WINDOW_FILES;
        if (GetID != nNewWindow)
        {
          ProgramState.StartWindow = nNewWindow;
          if (nNewWindow != GetID)
          {
            GUIWindowManager.ReplaceWindow(nNewWindow);
          }
        }
        else
        {
          if (facadeLayout.Count <= 0)
          {
            GUIControl.FocusControl(GetID, btnLayouts.GetID);
          }
        }
      }
      if (lastApp != null)
      {
        lastApp.LoadFiles();
      }
      UpdateButtonStates();
      UpdateListControl();
    }

    protected override void OnClicked(int controlId, GUIControl control, MediaPortal.GUI.Library.Action.ActionType actionType)
    {
      base.OnClicked(controlId, control, actionType);

      if (control == btnRefresh)
      {
        if (lastApp == null) return;
        OnAppItemRefresh(lastApp);
      }
    }

    public override bool OnMessage(GUIMessage message)
    {
      switch (message.Message)
      {
        case GUIMessage.MessageType.GUI_MSG_ITEM_FOCUS_CHANGED:
          {
            int iControl = message.SenderControlId;
            if (iControl == facadeLayout.GetID)
            {
              if (lastApp != null)
              {
                lastApp.ResetThumbs();
              }
            }
          }
          break;
      }
      return base.OnMessage(message);
    }

    public override void OnAction(MediaPortal.GUI.Library.Action action)
    {
      if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PARENT_DIR  || action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
      {
        // <U> keypress
        BackItemClicked();
        UpdateButtonStates();
        return;
      }

      //      if (action.wID == Action.ActionType.ACTION_CLOSE_DIALOG || action.wID == Action.ActionType.ACTION_PREVIOUS_MENU)
      if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CLOSE_DIALOG)
      {
        SaveFolderSettings("");
        GUIWindowManager.ShowPreviousWindow();
        return;
      }

      if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
      {
        OnInfo(GetSelectedItemNo());
        return;
      }
      base.OnAction(action);
    }

    protected override void OnShowContextMenu()
    {
      if (!facadeLayout.Focus) return;
      GUIListItem item = facadeLayout.SelectedListItem;
      if (item == null) return;
      if (item.MusicTag == null) return;

      FileItem fileItem = item.MusicTag as FileItem;
      AppItem appItem = item.MusicTag as AppItem;
      if (appItem != null)
        OnShowAppItemContextMenu(appItem);
      else if (fileItem != null)
        OnShowFileItemContextMenu();
    }

    void OnShowAppItemContextMenu(AppItem appItem)
    {
      GUIDialogMenu dlg = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      if (dlg == null)
        return;
      dlg.Reset();
      dlg.SetHeading(498); // menu

      if (appItem.GUIRefreshPossible && appItem.EnableGUIRefresh)
        dlg.AddLocalizedString(184);    // Refresh

      dlg.DoModal(GetID);
      if (dlg.SelectedId == -1)
        return;
      switch (dlg.SelectedId)
      {
        case 184: // Refresh
          OnAppItemRefresh(appItem);
          break;
      }
    }

    void OnShowFileItemContextMenu()
    {
      int itemNo = facadeLayout.SelectedListItemIndex;

      GUIDialogMenu dlg = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      if (dlg == null)
        return;
      dlg.Reset();
      dlg.SetHeading(498); // menu

      dlg.AddLocalizedString(13041);    //Show File Info
      //dlg.AddLocalizedString(930);    //Add to favorites
      //dlg.AddLocalizedString(931);    //Rating

      dlg.DoModal(GetID);
      if (dlg.SelectedId == -1)
        return;
      switch (dlg.SelectedId)
      {
        case 13041: // Show album info
          OnInfo(GetSelectedItemNo());
          break;

        case 930: // add to favorites
          //AddSongToFavorites(item);
          break;

        case 931: // Rating
          OnSetRating(facadeLayout.SelectedListItemIndex);
          break;
      }
    }

    void OnAppItemRefresh(AppItem appItem)
    {
      appItem.Refresh(true);
      lastFilepath = appItem.DefaultFilepath();
      // todo: reset viewHandler
      UpdateButtonStates();
      UpdateListControl();
    }

    protected override void OnInfo(int iItem)
    {
      if (lastApp == null) return;

      selectedItemIndex = GetSelectedItemNo();
      GUIListItem item = GetSelectedItem();
      FileItem curFile = null;

      if (item.Label.Equals(ProgramUtils.cBackLabel)) return;
      if (item.IsFolder) return;

      if ((item.MusicTag != null) && (item.MusicTag is FileItem))
      {
        curFile = (FileItem)item.MusicTag;
      }

      bool ovVisible = mapSettings.OverviewVisible;
      ProgramInfoAction modalResult = ProgramInfoAction.LookupFileInfo;
      int selectedFileID = -1;
      lastApp.OnInfo(item, ref ovVisible, ref modalResult, ref selectedFileID);
      if ((null != curFile) && (modalResult == ProgramInfoAction.LookupFileInfo))
      {
        FileItem scrapeFile = lastApp.Files.GetFileByID(selectedFileID);
        if (null != scrapeFile)
        {
          int scrapeIndex = lastApp.Files.IndexOf(scrapeFile);
          if (-1 != scrapeIndex)
          {
            GUIControl.SelectItemControl(GetID, facadeLayout.GetID, scrapeIndex + 1);
          }
          ScrapeFileInfo(scrapeFile);
        }
      }
      mapSettings.OverviewVisible = ovVisible;
      UpdateListControl();
    }

    protected void OnSetRating(int itemNumber)
    {
      GUIListItem item = facadeLayout[itemNumber];
      if (item == null)
        return;
      FileItem curFile = item.MusicTag as FileItem;
      if (curFile == null)
        return;

      GUIDialogSetRating dialog = (GUIDialogSetRating)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_RATING);

      dialog.Rating = curFile.Rating;
      dialog.SetTitle(String.Format("{0}", curFile.Title));

      dialog.DoModal(GetID);

      facadeLayout[itemNumber].MusicTag = curFile;
      curFile.Rating = dialog.Rating;
      curFile.Write();

      if (dialog.Result == GUIDialogSetRating.ResultCode.Previous)
      {
        while (itemNumber > 0)
        {
          itemNumber--;
          item = facadeLayout[itemNumber];
          if (!item.IsFolder && !item.IsRemote)
          {
            OnSetRating(itemNumber);
            return;
          }
        }
      }

      if (dialog.Result == GUIDialogSetRating.ResultCode.Next)
      {
        while (itemNumber + 1 < facadeLayout.Count)
        {
          itemNumber++;
          item = facadeLayout[itemNumber];
          if (!item.IsFolder && !item.IsRemote)
          {
            OnSetRating(itemNumber);
            return;
          }
        }
      }
    }

    #endregion

    #region Display

    protected override void UpdateButtonStates()
    {
      base.UpdateButtonStates();

      if (lastApp == null)
      {
        btnViews.IsEnabled = false;
        btnRefresh.IsVisible = false;

        string strText = ProgramSettings.ReadSetting(ProgramUtils.cPLUGINTITLE);
        if ((strText != "") && (strText != null))
        {
          GUIPropertyManager.SetProperty("#currentmodule", strText);
        }
        else
        {
          GUIPropertyManager.SetProperty("#currentmodule", GUILocalizeStrings.Get(0));
        }
      }
      else
      {
        btnViews.IsEnabled = true;
        btnRefresh.IsVisible = lastApp.GUIRefreshPossible && lastApp.EnableGUIRefresh;
        
        if ((ViewHandler.CurrentView != null) && (ViewHandler.MaxLevels > 0))
        {
          GUIPropertyManager.SetProperty("#currentmodule", ViewHandler.LocalizedCurrentView);
        }
        else
        {
          GUIPropertyManager.SetProperty("#currentmodule", lastApp.Title);
        }
      }
    }

    void RenderThumbnail(float timePassed)
    {
      // does the thumb needs replacing??
      long now = (DateTime.Now.Ticks/10000);
      long timeElapsed = now - slideTime;
      if (timeElapsed >= (slideSpeed))
      {
        RefreshThumbnail();
        // only refresh the picture, don't refresh the other data otherwise scrolling of labels is interrupted!
      }
    }

    void RefreshThumbnail()
    {
      AppItem appWithImg = lastApp;
      GUIListItem item = GetSelectedItem();

      if (item == null) return;
      if (appWithImg == null)
      {
        if (item.MusicTag == null) return;
        appWithImg = item.MusicTag as AppItem;
        if (appWithImg == null) return;
      }

      ThumbnailPath = "";
      if (item.ThumbnailImage != ""
        && item.ThumbnailImage != GUIGraphicsContext.Skin + @"\media\DefaultFolderBig.png"
        && item.ThumbnailImage != GUIGraphicsContext.Skin + @"\media\DefaultAlbum.png"
        )
      {
        // only show big thumb if there is really one....
        ThumbnailPath = appWithImg.GetCurThumb(item); // some modes look for thumbs differently
      }

      appWithImg.NextThumb(); // try to find a next thumbnail
      slideTime = (DateTime.Now.Ticks/10000); // reset timer!
    }

    bool ThereAreAppsToDisplay()
    {
      if (lastApp == null)
      {
        return true; // root has apps
      }
      else
      {
        return lastApp.SubItemsAllowed(); // grouper items for example
      }
    }

    bool ThereAreFilesOrLinksToDisplay()
    {
      return (lastApp != null); // all apps can have files except the root
    }

    bool IsBackButtonNecessary()
    {
      return (lastApp != null); // always show back button except for root
    }

    void UpdateListControl()
    {
      int TotalItems = 0;
      GUIControl.ClearControl(GetID, facadeLayout.GetID);

      if (IsBackButtonNecessary())
      {
        ProgramUtils.AddBackButton(facadeLayout);
      }

      if (ThereAreAppsToDisplay())
      {
        TotalItems = TotalItems + DisplayApps();
      }

      if (ThereAreFilesOrLinksToDisplay())
      {
        TotalItems = TotalItems + DisplayFiles();
      }

      if (lastApp != null)
      {
        facadeLayout.Sort(new ProgramSort(CurrentSortMethod, CurrentSortAsc));
      }


      //string itemCountText = String.Format("{0} {1}", TotalItems, GUILocalizeStrings.Get(632));
      GUIPropertyManager.SetProperty("#itemcount", TotalItems.ToString());

      if (selectedItemIndex >= 0)
      {
        GUIControl.SelectItemControl(GetID, facadeLayout.GetID, selectedItemIndex);
      }
    }

    int DisplayFiles()
    {
      int totalFiles = 0;
      if (lastApp == null)
      {
        return totalFiles;
      }
      if (ProgramState.View != lastApp.CurrentView)
      {
        lastApp.LoadFiles();
        lastApp.CurrentView = ProgramState.View;
      }
      totalFiles = lastApp.DisplayFiles(this.lastFilepath, facadeLayout);
      return (totalFiles);
    }

    int DisplayApps()
    {
      int totalApps = 0;
      foreach (AppItem app in apps.appsOfFatherID(GetCurrentFatherID()))
      {
        if (app.Enabled)
        {
          totalApps = totalApps + 1;
          GUIListItem item = new GUIListItem(app.Title);
          if (app.Imagefile != "")
          {
            item.ThumbnailImage = app.Imagefile;
            item.IconImageBig = app.Imagefile;
            item.IconImage = app.Imagefile;
          }
          else
          {
            if (app.SourceType == myProgSourceType.APPEXEC)
            {
              item.ThumbnailImage = GUIGraphicsContext.Skin + @"\media\DefaultAlbum.png";
              item.IconImageBig = GUIGraphicsContext.Skin + @"\media\DefaultAlbum.png";
              item.IconImage = GUIGraphicsContext.Skin + @"\media\DefaultDVDEmpty.png";
            }
            else
            {
              item.ThumbnailImage = GUIGraphicsContext.Skin + @"\media\DefaultFolderBig.png";
              item.IconImageBig = GUIGraphicsContext.Skin + @"\media\DefaultFolderBig.png";
              item.IconImage = GUIGraphicsContext.Skin + @"\media\DefaultFolderNF.png";
            }
          }
          item.MusicTag = app;
          item.IsFolder = (app.SourceType != myProgSourceType.APPEXEC); // pseudo-folder for all but appexec
          item.OnItemSelected += new GUIListItem.ItemSelectedHandler(OnAppItemSelected);
          facadeLayout.Add(item);
        }
      }
      return (totalApps);
    }

    string BuildHistoryKey(AppItem app, int viewLevel, string pathSub)
    {
      int appID;
      if (app != null)
      {
        appID = app.AppID;
      }
      else
      {
        appID = 1; // root
      }
      return String.Format("app{0}#level{1}#sub_{2}", appID, viewLevel, pathSub);
    }

    void SaveItemIndex(string value, AppItem app, string pathSub)
    {
      string key = BuildHistoryKey(app, ViewHandler.CurrentLevel, pathSub);
      itemHistory.Set(value, key);
    }

    void RestoreItemIndex(AppItem app, string pathSub)
    {
      string key = BuildHistoryKey(app, ViewHandler.CurrentLevel, pathSub);
      string itemHist = itemHistory.Get(key);
      if (itemHist != "")
      {
        int itemIndex = ProgramUtils.StrToIntDef(itemHist, -1);
        if ((itemIndex >= 0) && (itemIndex <= facadeLayout.Count - 1))
        {
          GUIControl.SelectItemControl(GetID, facadeLayout.GetID, itemIndex);
        }
      }
    }

    #endregion 

    #region EventHandlers

    void FileItemClicked(GUIListItem item)
    {
      // file item was clicked => launch it!
      if (lastApp != null)
      {
        mapSettings.LastAppID = lastApp.AppID;
        lastFilepath = lastApp.DefaultFilepath();
        lastApp.LaunchFile(item);
        lastApp.LoadFiles();
        UpdateListControl();
      }
      else
      {
        // Hmmm... This must be APPEXEC
        if (item.MusicTag != null)
        {
          if (item.MusicTag is AppItem)
          {
            bool bPinOk = true;
            AppItem candidate = (AppItem)item.MusicTag;
            if (candidate.Pincode > 0)
            {
              bPinOk = candidate.CheckPincode();
            }
            if (bPinOk)
            {
              ((AppItem)item.MusicTag).LaunchFile(item);
            }
          }
        }
      }
    }

    void FolderItemClicked(GUIListItem item)
    {
      if (item.MusicTag != null)
      {
        if (item.MusicTag is AppItem)
        {
          bool bPinOk = true;
          AppItem candidate = (AppItem) item.MusicTag;
          if (candidate.Pincode > 0)
          {
            bPinOk = candidate.CheckPincode();
          }
          if (bPinOk)
          {
            SaveItemIndex(GetSelectedItemNo().ToString(), lastApp, lastFilepath);
            lastApp = candidate;
            mapSettings.LastAppID = lastApp.AppID;
            lastFilepath = lastApp.DefaultFilepath();
            ViewHandler.CurrentLevel = 0;
          }
        }
        else if (item.MusicTag is FileItem)
        {
          SaveItemIndex(GetSelectedItemNo().ToString(), lastApp, lastFilepath);
          // example: subfolder in directory-cache mode
          // => set filepath which will be a search criteria for sql / browse
          if (lastFilepath == "")
          {
            // first subfolder
            lastFilepath = lastApp.FileDirectory + "\\" + item.Label;
          }
          else
          {
            // subsequent subfolder
            lastFilepath = lastFilepath + "\\" + item.Label;
          }
        }
        else if (item.MusicTag is ProgramFilterItem)
        {
          AddNextFilter(item);
        }
        UpdateListControl();
      }
      else
      {
        // tag is null
        // example: subfolder in directory-browse mode
        SaveItemIndex(GetSelectedItemNo().ToString(), lastApp, lastFilepath);
        lastFilepath = item.Path;
        UpdateListControl();
      }
    }

    void BackItemClicked()
    {
      if (lastApp != null)
      {
        if ((lastFilepath != null) && (lastFilepath != "") && (lastFilepath != lastApp.FileDirectory))
        {
          // back item in filelist clicked
          string newFilepath = Path.GetDirectoryName(lastFilepath);
          lastFilepath = newFilepath;
        }
        else
        {
          if (ViewHandler.RemoveFilterItem())
          {
            ProgramFilterItem curFilter;
            // force reload, this will load the next filter-level.....
            lastApp.LoadFiles();
            // auto-remove filters if there is only ONE EMPTY Filteritem
            // displaying
            bool doAutoRemove = ((lastApp.Files.Count == 1) && (ViewHandler.IsFilterQuery));
            while (doAutoRemove)
            {
              doAutoRemove = false;
              if (lastApp.Files[0] is ProgramFilterItem)
              {
                curFilter = lastApp.Files[0] as ProgramFilterItem;
                if ((curFilter.Title == "") && (curFilter.Title2 == ""))
                {
                  if (ViewHandler.RemoveFilterItem())
                  {
                    lastApp.LoadFiles();
                    doAutoRemove = ((lastApp.Files.Count == 1) && (ViewHandler.IsFilterQuery));
                  }
                }
              }
            }
          }
          else
          {
            // back item in application list clicked
            // go to father item
            lastApp = apps.GetAppByID(lastApp.FatherID);
            if (lastApp != null)
            {
              mapSettings.LastAppID = lastApp.AppID;
              lastFilepath = lastApp.DefaultFilepath();
            }
            else
            {
              // back to home screen.....
              mapSettings.LastAppID = - 1;
              lastFilepath = "";
            }
          }
        }
        UpdateButtonStates();
        UpdateListControl();
        RestoreItemIndex(lastApp, lastFilepath);
      }
      else
      {
        // from root.... go back to main menu
        GUIWindowManager.ShowPreviousWindow();
      }


    }

    void AddNextFilter(GUIListItem item)
    {
      ProgramFilterItem curFilter;
      SaveItemIndex(GetSelectedItemNo().ToString(), lastApp, lastFilepath);
      ViewHandler.AddFilterItem(item.MusicTag as ProgramFilterItem);
      if (lastApp != null)
      {
        // force reload, this will load the next filter-level.....
        lastApp.LoadFiles();
        // check if the next filter is only displaying ONE EMPTY item
        // if yes, autoselect this filteritem
        bool doAutoSelect = ((lastApp.Files.Count == 1) && (ViewHandler.IsFilterQuery));
        while (doAutoSelect)
        {
          doAutoSelect = false;
          if (lastApp.Files[0] is ProgramFilterItem)
          {
            curFilter = lastApp.Files[0] as ProgramFilterItem;
            if ((curFilter.Title == "") && (curFilter.Title2 == ""))
            {
              ViewHandler.AddFilterItem(curFilter);
              lastApp.LoadFiles();
              doAutoSelect = ((lastApp.Files.Count == 1) && (ViewHandler.IsFilterQuery));
            }
          }
        }
      }
    }

    void OnAppItemSelected(GUIListItem item, GUIControl parent)
    {
      ThumbnailPath = "";
      if (item.ThumbnailImage != ""
        && item.ThumbnailImage != GUIGraphicsContext.Skin + @"\media\DefaultFolderBig.png"
        && item.ThumbnailImage != GUIGraphicsContext.Skin + @"\media\DefaultAlbum.png")
      {
        // only show big thumb if there is really one....
        ThumbnailPath = item.ThumbnailImage;
      }

      GUIFilmstripControl filmstrip = parent as GUIFilmstripControl;
      if (filmstrip != null)
      {
        filmstrip.InfoImageFileName = ThumbnailPath;
      }
    }

    protected override void OnClick(int iItem)
    {
      GUIListItem item = GetSelectedItem();
      if (!item.IsFolder)
      {
        selectedItemIndex = GetSelectedItemNo();
        // non-folder item clicked => always a fileitem!
        FileItemClicked(item);
      }
      else
      {
        // folder-item clicked.... 
        selectedItemIndex = - 1;
        if (item.Label.Equals(ProgramUtils.cBackLabel))
        {
          BackItemClicked();
          UpdateButtonStates();
        }
        else
        {
          // application-item or subfolder
          FolderItemClicked(item);
          UpdateButtonStates();
        }
      }
    }

    #endregion 
  }
}
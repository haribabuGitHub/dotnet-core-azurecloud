import { IRoute } from '../../../services/route-navigation.service';
import { Component, OnInit, ChangeDetectorRef, AfterViewInit } from '@angular/core';
import { RouteNavigationService } from '../../../services/route-navigation.service';
import { DxcConfirmationDialogService, ConfigurationsetupService, MessageService } from '@dxc-technology/halstack-angular';
import { Router } from '@angular/router';
import { interval } from 'rxjs';
@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.scss']
})
export class SidenavComponent implements OnInit, AfterViewInit {
  workScreen: Array<IRoute>;
  currentselectionId = '';
  currentRoute: Array<IRoute>;
  leftAccordList: Array<any>;
  interval:any = null;
  constructor(private routeNavigationService: RouteNavigationService,
    private toasterConfig: MessageService,
    private router: Router,
    private cd: ChangeDetectorRef,
    public config: ConfigurationsetupService,
    private dxcConfirmationDialogService: DxcConfirmationDialogService) {
    this.currentRoute = [];
  }

  ngAfterViewInit(): void {
    this.interval = setInterval(() => {
      if (this.config.configservice && this.config.configservice.Resources && this.config.configservice.Resources?.workProgress?.description) {
        this.leftAccordList = [{
          "title": this.config.configservice.Resources?.workProgress?.description,
          "active": true,
          "ref": "workprogress"
        }];
        clearInterval(this.interval);
      }
    }, 200);
  }

  ngOnInit() {
    this.routeNavigationService.getWorkScreen().subscribe(x => {
      this.workScreen = x;
      this.currentselectionId = this.routeNavigationService.currentScreenId;
      this.cd.detectChanges();
    });

    interval(100).subscribe(x => {
      try {
        const screenId = this.routeNavigationService.currentScreenId;
        const ifr: any = document.getElementById(screenId);
        if (ifr === null) {
          return false;
        }
        const ifrDoc = ifr.contentDocument || ifr.contentWindow.document;
        if (ifrDoc === null) {
          return false;
        }
        const theForm = ifrDoc.getElementById('frmData');
        if (theForm === null) {
          return false;
        }
        const isFormDirty = theForm.getAttribute('claimsFormDirty');
        for (let i = 0; i < this.workScreen.length; i++) {
          if (this.workScreen[i].screenId === screenId) {
            this.workScreen[i].dirty = isFormDirty === 'true' ? true : false;
            break;
          }
        }

      } catch (ex) {
        console.log(this.config.configservice.Resources.dirtyCheck?.description, ex);
      }
    });
  }

  closeScreen = (workScreen) => {
    let isFormDirty = false;
    const screenId = workScreen.screenId;
    const ifr: any = document.getElementById(screenId);
    if (ifr === null) {
      return false;
    }
    const ifrDoc = ifr.contentDocument || ifr.contentWindow.document;
    if (ifrDoc === null) {
      return false;
    }
    const theForm = ifrDoc.getElementById('frmData');
    if (theForm === null) {
      return false;
    }
    isFormDirty = theForm.getAttribute('claimsFormDirty') === 'true' ? true : false;
    if (!isFormDirty) {
      this.routeNavigationService.setscreenCloseNavigate(workScreen);
    } else {
      const options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.cancelChanges?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.confirmTitle?.description
      };

      this.dxcConfirmationDialogService.confirm(options);
      this.dxcConfirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.routeNavigationService.setscreenCloseNavigate(workScreen);
          this.currentRoute = [];
        }
      });
    }
  }

  workInProgress = (event, accordFor) => {
    accordFor.active = event;
  }

  selected(workScreen) {
    this.routeNavigationService.setscreenNavigate(workScreen);
    this.routeNavigationService.currentScreenId = workScreen.screenId;
  }
}

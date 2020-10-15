import { IRoute } from '../../../services/route-navigation.service';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { RouteNavigationService } from '../../../services/route-navigation.service';
import { ConfirmationDialogService, ConfigurationsetupService, MessageService } from 'dxc-claims-lib';
import { Router } from '@angular/router';
import { interval } from 'rxjs';
@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.scss']
})
export class SidenavComponent implements OnInit {
  workScreen: Array<IRoute>;
  // isFormDirty = false;
  currentselection: any;
  constructor(private routeNavigationService: RouteNavigationService,
    private toasterConfig: MessageService,
    private router: Router,
    private cd: ChangeDetectorRef,
    public config: ConfigurationsetupService,
    private confirmationDialogService: ConfirmationDialogService) {
    // this.workScreen = Array<IworkScreen>();
  }

  ngOnInit() {
    // this.routeNavigationService.getFormCtrl().subscribe((x) => { this.isFormDirty = x.dirty; });
    this.routeNavigationService.getWorkScreen().subscribe(x => {
      this.workScreen = x;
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
        console.log('Dirty Check', ex);
      }
    });
  }

  selected(workScreen) {
    this.routeNavigationService.setscreenNavigate(workScreen);
    this.routeNavigationService.currentScreenId = workScreen.screenId;
  }
}

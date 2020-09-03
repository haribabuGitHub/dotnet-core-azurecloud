import { Component, OnInit } from '@angular/core';
import { RouteNavigationService, IworkScreen } from '../../services/route-navigation.service';
import { ConfirmationDialogService, ConfigurationsetupService, MessageService } from 'dxc-claims-lib';
import { Router } from '@angular/router';
@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.scss']
})
export class SidenavComponent implements OnInit {
  workScreen: Array<IworkScreen>;
  isFormDirty = false;
  currentselection: any;
  constructor(private routeNavigationService: RouteNavigationService,
     private toasterConfig: MessageService,
     private router: Router,
     public config: ConfigurationsetupService,
     private confirmationDialogService: ConfirmationDialogService) {
    this.workScreen = Array<IworkScreen>();
  }

  ngOnInit() {
    this.routeNavigationService.getFormCtrl().subscribe((x) => { this.isFormDirty = x.dirty; });
    this.routeNavigationService.getWorkScreen().subscribe(x => {
      if (typeof (x) === 'number') {
        this.currentselection = null;
        this.workScreen.splice(x, 1);
      } else {
        let isFound = false;
        for (let i = 0; i < this.workScreen.length; i++) {
          if (this.workScreen[i].name === x.name) {
            isFound = true;
            break;
          }
        }
        if (!isFound) {
          this.workScreen.push(x);
        }
        this.currentselection = x;
      }
      this.isFormDirty = false;
    });
  }
  
  selected(workScreen) {
    if (!this.isFormDirty) {
      this.isFormDirty = false;
      this.router.navigateByUrl(workScreen.href);
      this.currentselection = workScreen;
      this.toasterConfig.Clear();
    } else {
      const options = {
        title: this.config.configservice.Resource.confirmation,
        message: this.config.configservice.Resource.cancelChanges,
        cancelText: 'Cancel',
        confirmText: this.config.configservice.Resource.confirmTitle
      };

      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.isFormDirty = false;
          this.router.navigateByUrl(workScreen.href);
          this.currentselection = workScreen;
          this.toasterConfig.Clear();
        }
      });
      return false;
    }
  }
}

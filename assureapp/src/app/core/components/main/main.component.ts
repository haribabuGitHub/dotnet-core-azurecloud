import { ClaimsModule, IRoute } from './../../../services/route-navigation.service';
import { RouteNavigationService } from '../../../services/route-navigation.service';
import { MainService } from './main.service';
import { CoreEvent } from './../../enums/core-event.enum';
import { SharedService } from './../../services/shared.service';
import { ResizeService, SCREEN_SIZE, ConfigurationsetupService } from 'dxc-claims-lib';
import { MatSidenav } from '@angular/material';
import { Component, OnInit, HostBinding, ViewChild } from '@angular/core';
import { Router, ActivatedRoute, Event, NavigationEnd, NavigationStart } from '@angular/router';
import { delay } from 'rxjs/operators';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-main',
  templateUrl: './main.component.html',
  styleUrls: ['./main.component.scss']
})
export class MainComponent implements OnInit {
  @HostBinding('attr.ngNoHost') noHost = '';
  @ViewChild('sidenav', { static: false }) sidenav: MatSidenav;

  size;
  routerIcon: any;
  previousState: string;
  error = false;
  mode = 'side';
  subscription: Subscription;

  constructor(private router: Router,
    private activatedRoute: ActivatedRoute,
    private sharedServiceEvent: SharedService,
    private resizeSvc: ResizeService,
    private routeNavigationService:
      RouteNavigationService,
    private config: ConfigurationsetupService,
    private mainService: MainService) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        if (x > 2) {
          if (this.sidenav) {
            this.sidenav.open();
          }
          this.mode = 'side';
        } else {
          this.mode = 'over';
          if (this.sidenav) {
            this.sidenav.close();
          }
        }
      });

    this.sharedServiceEvent.getEvent().subscribe((coreEvent: CoreEvent) => {
      if (this.sidenav.opened) {
        this.sidenav.close();
      } else {
        if (this.sidenav) {
          this.sidenav.open();
        }
      }
    });
  }

  ngOnInit() {
    this.router.events.subscribe((event: Event) => {
      if (event instanceof NavigationStart) {
        if (event && event.url.indexOf('/logout') >= 0) {
          this.error = true;
        }
      }
    });

    this.mainService.getSettings().subscribe((response) => {
      this.config.configservice.Settings = response.settings;
      this.config.configservice.Resource = response.commonValidations;
      // this.sharedServiceEvent.sendEvent(CoreEvent.SETTINGLOAD);
    });
    // const route: IRoute = {
    //   screenId: '',
    //   title: 'Configuration Manager',
    //   moduleName: ClaimsModule.BASE,
    //   url: 'menu'
    // };
    // setTimeout(() => {
    //   this.routeNavigationService.setscreenNavigate(route);
    // });
  }
}

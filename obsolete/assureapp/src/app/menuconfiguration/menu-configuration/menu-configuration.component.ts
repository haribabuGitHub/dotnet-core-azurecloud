import { List } from 'immutable';
import { ResizeService } from 'dxc-claims-lib';
import { Router } from '@angular/router';
import { RouteNavigationService, IRoute, ClaimsModule } from './../../services/route-navigation.service';
import { Component, OnInit, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
import { ModuleNames } from 'ag-grid-community';
import { MenuConfigurationService } from './menu-configuration.service';
import { delay } from 'rxjs/operators';
import { Subscription } from 'rxjs';
import { MatSlideToggleChange } from '@angular/material';
import { ThemeService } from 'dxc-claims-lib';
import { LocalStorageService } from 'angular-2-local-storage';
@Component({
  selector: 'app-menu-configuration',
  templateUrl: './menu-configuration.component.html',
  styleUrls: ['./menu-configuration.component.scss']
})
export class MenuConfigurationComponent implements OnInit {
  moduleName = ClaimsModule;
  utMenuResources = [];
  txtSearch = '';
  themeswitchicon:boolean;
  sizeIndicate;
  @ViewChild('dialogstart', { read: ElementRef, static: false }) dialogstart: ElementRef;
  @ViewChild('returntoend', { read: ElementRef, static: false }) returntoend: ElementRef;
  @ViewChild('dialogend', { read: ElementRef, static: false }) dialogend: ElementRef;

  private isThemeOn: boolean = false;

  @Output() clickEvent = new EventEmitter<any>();
  constructor(private router: Router,
    private routeNavigationService: RouteNavigationService,
    private menuConfigService: MenuConfigurationService,
    private resizeSvc: ResizeService,
    private el: ElementRef,
    private themeService: ThemeService,
    private localStorageService: LocalStorageService
  ) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.sizeIndicate = x;
      });
      this.isThemeOn = this.localStorageService.get('theme') != null && this.localStorageService.get('theme') != '' &&  this.localStorageService.get('theme').toString() == 'dark'? true :  false;
  }

  ngOnInit() {
    this.menuConfigService.getUtilityMenu().subscribe((response) => {
      this.utMenuResources = response._embedded.menuList;
    });
  }

  open = (title: string, moduleName: ClaimsModule, url: string) => {
    const route: IRoute = {
      screenId: '',
      title,
      moduleName,
      url
    };

    this.routeNavigationService.setscreenNavigate(route);
    this.clickEvent.emit(route);
  }

  startKeyPress($event: any) {
    if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
      if (this.returntoend.nativeElement.focus) {
        this.returntoend.nativeElement.tabindex = "0";
        this.returntoend.nativeElement.focus();
      }
    }
  }
  endFocus($event: any) {
    if (this.dialogstart.nativeElement.focus)
      this.dialogstart.nativeElement.focus();
  }

  returnFocusOut($event: any) {
    this.returntoend.nativeElement.tabindex = "-1";
  }

  updateFunc(e:MatSlideToggleChange) {
   
    if (e.checked==true)
    {
      this.themeService.setThemeName('dark');
     // localStorage.setItem('togglevalue',JSON.stringify(e.checked));
    }  
    else if(e.checked==false)
    {
     // localStorage.setItem('togglevalue',JSON.stringify(e.checked));
      this.themeService.setThemeName('light');
    }
  
  }
}

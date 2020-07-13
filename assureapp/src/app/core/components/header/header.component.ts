import { HeaderService } from './header.service';
import { List } from 'immutable';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { ConfirmationDialogService } from 'assureclaims-common';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit, OnDestroy {
  userZones: List<any>;
  useLoginName = '';
  showDefaultImage = false;
  userPhoto = '';
  selectedIndex = 1;

  constructor(private helper: HeaderService,

    private confirmationDialogService: ConfirmationDialogService) {




  }

  ngOnInit() {
    this.useLoginName = window.localStorage.getItem('rma.csc.com.setfullName');
    this.helper.getUserLogo().subscribe((response) => {
      if (response != null) {
        this.userPhoto = response;

      } else {
        this.showDefaultImage = true;
      }
    });


  }

  ngOnDestroy(){
    ///this.router.uns
  }

  logout = () => {
    const options = {
      title: 'CONFIRM.DOWNLOAD.JOB.TITLE',
      message: 'CONFIRM.DOWNLOAD.JOB.MESSAGE',
      cancelText: 'CONFIRM.DOWNLOAD.JOB.CANCELTEXT',
      confirmText: 'CONFIRM.DOWNLOAD.JOB.CONFIRMTEXT'
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        //do something if confirmed is true
      }
    });
  }


}

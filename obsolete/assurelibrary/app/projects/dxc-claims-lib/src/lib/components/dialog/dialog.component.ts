import { Component, OnInit, Input, Output, EventEmitter, ViewChild, ElementRef, Provider } from '@angular/core';

@Component({
  selector: 'dxc-claims-dialog',
  templateUrl: './dialog.component.html',
  styleUrls: ['./dialog.component.scss']
})
export class DialogComponent implements OnInit {
  @Input() overlay: boolean = true;
  @Input() isCloseVisible: boolean;
  @Input() padding: any;
  @Input() arialabelledby: string;
  @Input() ariadescribedby: string;
  @Input() closeTitle = 'Close';
  @Output() onCloseClick = new EventEmitter<any>();
  @Output() onBackgroundClick = new EventEmitter<any>();
  @ViewChild('dialogstart', { read: ElementRef, static: false }) dialogstart: ElementRef;
  @ViewChild('returntoend', { read: ElementRef, static: false }) returntoend: ElementRef;
  @ViewChild('dialogend', { read: ElementRef, static: false }) dialogend: ElementRef;

  constructor() { }

  ngOnInit() {
  }

  startKeyPress($event: any) {
    if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
      if (this.returntoend.nativeElement.focus) {
        this.returntoend.nativeElement.tabindex = "0";
        this.returntoend.nativeElement.focus();
      }
    }
    else if ($event.keyCode == 27) {
      this.onCloseClick.emit($event);
    }
  }

  endFocus($event: any) {
    if (this.dialogstart.nativeElement.focus)
      this.dialogstart.nativeElement.focus();
  }

  returnFocusOut($event: any) {
    this.returntoend.nativeElement.tabindex = "-1";
  }

  public onCloseHandler($event: any): void {
    this.onCloseClick.emit($event);
  }

  public onBackgroundClickHandler($event: any): void {
    this.onBackgroundClick.emit($event);
  }
}

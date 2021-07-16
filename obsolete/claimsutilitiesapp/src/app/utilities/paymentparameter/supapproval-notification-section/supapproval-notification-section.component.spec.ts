import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SupapprovalNotificationSectionComponent } from './supapproval-notification-section.component';

describe('SupapprovalNotificationSectionComponent', () => {
  let component: SupapprovalNotificationSectionComponent;
  let fixture: ComponentFixture<SupapprovalNotificationSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SupapprovalNotificationSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SupapprovalNotificationSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClientinformationsetupComponent } from './clientinformationsetup.component';

describe('ClientinformationsetupComponent', () => {
  let component: ClientinformationsetupComponent;
  let fixture: ComponentFixture<ClientinformationsetupComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ClientinformationsetupComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClientinformationsetupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

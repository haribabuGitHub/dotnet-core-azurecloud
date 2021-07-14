import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AdmintablesComponent } from './admintables.component';

describe('AdmintablesComponent', () => {
  let component: AdmintablesComponent;
  let fixture: ComponentFixture<AdmintablesComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [AdmintablesComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AdmintablesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

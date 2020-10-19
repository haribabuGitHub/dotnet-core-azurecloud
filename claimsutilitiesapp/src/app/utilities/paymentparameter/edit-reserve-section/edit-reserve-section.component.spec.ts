import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EditReserveSectionComponent } from './edit-reserve-section.component';

describe('EditReserveSectionComponent', () => {
  let component: EditReserveSectionComponent;
  let fixture: ComponentFixture<EditReserveSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EditReserveSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EditReserveSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

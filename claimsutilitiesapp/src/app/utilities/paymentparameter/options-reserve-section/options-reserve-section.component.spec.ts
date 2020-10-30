import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OptionsReserveSectionComponent } from './options-reserve-section.component';

describe('OptionsReserveSectionComponent', () => {
  let component: OptionsReserveSectionComponent;
  let fixture: ComponentFixture<OptionsReserveSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OptionsReserveSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OptionsReserveSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

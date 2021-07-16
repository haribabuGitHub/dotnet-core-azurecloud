import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RollUpSectionComponent } from './roll-up-section.component';

describe('RollUpSectionComponent', () => {
  let component: RollUpSectionComponent;
  let fixture: ComponentFixture<RollUpSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RollUpSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RollUpSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

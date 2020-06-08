import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { BrsSectionComponent } from './brs-section.component';

describe('BrsSectionComponent', () => {
  let component: BrsSectionComponent;
  let fixture: ComponentFixture<BrsSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ BrsSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(BrsSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

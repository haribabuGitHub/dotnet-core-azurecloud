import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RegionalSettingSectionComponent } from './regional-setting-section.component';

describe('RegionalSettingSectionComponent', () => {
  let component: RegionalSettingSectionComponent;
  let fixture: ComponentFixture<RegionalSettingSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RegionalSettingSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RegionalSettingSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

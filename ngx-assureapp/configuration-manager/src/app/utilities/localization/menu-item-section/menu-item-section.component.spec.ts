import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MenuItemSectionComponent } from './menu-item-section.component';

describe('MenuItemSectionComponent', () => {
  let component: MenuItemSectionComponent;
  let fixture: ComponentFixture<MenuItemSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ MenuItemSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MenuItemSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
